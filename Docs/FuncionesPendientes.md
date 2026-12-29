# Funciones pendientes y guía de implementación

Este documento registra lo que falta implementar según la hoja de ruta. Las notas están aquí para no mezclar instrucciones de trabajo con el código fuente. No se deben usar arreglos ni colecciones predefinidas para almacenar tubos, capas o récords. Se conserva la decisión del proyecto de usar `ListaEnlazadaTubos` para el tablero, no `SimpleLinkedList<T>`.

## Estado actual de las estructuras

- `NodeColor` representa una capa: contiene su color y un enlace al siguiente nodo.
- `Tube` administra sus propios nodos `NodeColor`; la cima es la capa que se retira primero.
- `NodeTube` contiene un objeto `Tube` y el enlace al siguiente nodo del tablero.
- `ListaEnlazadaTubos` enlaza los tubos. Ya permite insertar al inicio y al final, obtener un tubo por posición, comprobar si está vacía y recorrer/mostrar los tubos.
- `Tube.mostrar()` ya recorre y muestra sus colores. No es una tarea pendiente.

## Estado de `Tube.cs`

La implementación de las operaciones descritas en la hoja de ruta está terminada y compila. Para cerrar esta etapa, falta ejecutar las pruebas enumeradas en «Pruebas antes de pasar a la interfaz» y corregir cualquier fallo que aparezca. La compilación por sí sola no demuestra que todos los movimientos funcionen.

## Estado del motor (`WaterSortGame.cs`)

Las operaciones principales ya tienen una estructura funcional:

- Agregar y consultar tubos.
- Validar posiciones y delegar movimientos a `Tube`.
- Detectar victoria.
- Buscar movimientos válidos para detectar bloqueo.
- Reservar `ReiniciarNivel()` para integrarlo después de crear el generador.

Antes de continuar, conviene probar el motor con movimientos válidos e inválidos. Al menos una jugada debe cambiar los tubos y una jugada rechazada no debe modificarlos. `EstaGanado()` debe comprobar una lista no vacía y un tablero vacío debe manejarse como un caso válido solo si así se define en las pruebas.

## Siguiente etapa: generador de niveles (`LevelGenerator.cs`)

### Propósito y responsabilidad

`WaterSortGame` será el dueño de las reglas del tablero. Mantendrá una `ListaEnlazadaTubos` y coordinará los objetos `Tube`. No tendrá referencias a Godot, escenas, botones ni nodos visuales. La lista se queda a cargo de enlazar y buscar tubos; cada `Tube` administra sus propias capas y puede transferir capas a otro tubo.

### Cómo construiremos el archivo

1. **Crear el estado del tablero.** Agregar un campo privado de tipo `ListaEnlazadaTubos`. El constructor inicializa una lista vacía. No guardar los tubos en arreglos ni colecciones predefinidas.
2. **Agregar y consultar tubos.** Crear un método público que reciba un `Tube` y lo agregue a la lista, y otro que devuelva un tubo por posición delegando en `DevolverTubo`. Mantener la numeración desde 1 que usa actualmente la lista.
3. **Intentar una jugada.** Crear un método que reciba posición de origen y destino. Primero rechaza posiciones iguales; después obtiene ambos tubos. Si alguna búsqueda devuelve `null`, devuelve que la jugada no se realizó. Si ambos existen, llama `origen.TransferirCapasA(destino)` y devuelve ese resultado. Así el motor coordina la jugada y `Tube` ejecuta el traslado de capas.
4. **Detectar victoria.** Recorrer los nodos de `ListaEnlazadaTubos`. La partida está ganada solo si cada tubo está vacío o está completo y puro (`Tube.EstaCompleto()`). Si encuentra un tubo parcialmente lleno o mezclado, devuelve `false`.
5. **Detectar bloqueo sin alterar el tablero.** Recorrer todos los pares de tubos distintos. Hay movimiento posible cuando un origen no está vacío, un destino no está lleno y el destino está vacío o su color superior coincide con el del origen. No llamar a `TransferirCapasA` para probar posibilidades, porque esa operación modifica el tablero. Devolver bloqueado solo si no existe ningún movimiento legal y todavía no se ganó.
6. **Preparar el reinicio.** El reinicio debe reconstruir el mismo tablero inicial, no vaciarlo y crear uno distinto. Para ello se conservarán nivel y semilla inicial y se solicitará al `LevelGenerator` volver a crear el tablero. Como `LevelGenerator` se desarrolla después, dejar esta operación para integrarla cuando exista; el tiempo no se reinicia aquí, pues lo administra el controlador/administrador de partida.

### Orden recomendado de implementación

Primero crear la clase y probar agregar/consultar tubos; después implementar e inspeccionar movimientos; luego victoria; después bloqueo. Integrar el reinicio cuando esté disponible `LevelGenerator`. Tras cada método, compilar y verificar tanto resultados válidos como entradas inválidas. El orden evita que la interfaz dependa de reglas incompletas.

### Objetivo de `LevelGenerator.cs`

Crear un tablero de partida desordenado a partir de una solución conocida. El objetivo no es mezclar colores al azar sin control: cada movimiento de mezcla debe ser inversible mediante una jugada legal del juego.

### Datos que debe calcular

Para un nivel recibido como parámetro:

- Nivel 1 y 2: 2 colores y 4 tubos.
- Nivel 3 y 4: 3 colores y 5 tubos.
- Nivel 5 y 6: 4 colores y 6 tubos.
- Nivel 7 y siguientes: subir de forma controlada la cantidad de colores y mantener siempre `tubos = colores + 2`.
- La capacidad de cada tubo será siempre 4.
- Cada color deberá aparecer exactamente cuatro veces.

### Construcción de la solución inicial

1. Crear una lista enlazada de tubos vacía.
2. Crear un tubo completo por cada color.
3. Insertar en él las cuatro capas del mismo color.
4. Agregar dos tubos vacíos para permitir movimientos.
5. Agregar todos los tubos a `ListaEnlazadaTubos` sin usar arreglos ni colecciones predefinidas para el tablero.

El estado inicial debe quedar completo y puro por color, con dos tubos vacíos. No hay que usar una representación visual para construir este estado.

### Generación mediante movimientos inversos

1. Recibir una semilla entera y crear un generador reproducible con esa semilla.
2. Seleccionar pares de tubos que permitan un movimiento legal.
3. Ejecutar solo movimientos inversibles: se puede tomar el grupo superior del origen si el destino está vacío o comparte el mismo color arriba.
4. Repetir el número de movimientos según la dificultad del nivel.
5. Al terminar, conservar la semilla y el nivel usados para generar el mismo tablero.

Consejo práctico: evita repetir continuamente movimientos que no cambien el tablero y conserva una solución conocida mediante una secuencia de movimientos invertidos. Antes de considerar válido un nivel, comprueba que existe al menos una secuencia legal hacia el estado resuelto.

### Métodos recomendados

- `Generar(int nivel, int semilla)`: devuelve una `ListaEnlazadaTubos` lista para el motor.
- `GenerarNivel(int nivel)`: genera una semilla a partir del nivel o usa una semilla proporcionada por el administrador de partida.
- `Reconstruir(int nivel, int semilla)`: devuelve exactamente el tablero original del mismo nivel y semilla.
- Métodos privados para calcular colores, crear el estado resuelto y desordenarlo.

Los nombres son orientativos; debe mantenerse una única interfaz entre el generador y `WaterSortGame`. No cambies `ReiniciarNivel()` hasta tener una forma clara de entregar el tablero reconstruido al motor.

### Integración con `WaterSortGame`

El flujo previsto será:

- `LevelGenerator` crea o reconstruye una `ListaEnlazadaTubos`.
- `WaterSortGame` reemplaza o recibe esa lista y comienza con el tablero generado.
- `ReiniciarNivel()` pide al generador reconstruir el nivel con su semilla original.
- El tiempo no se reinicia desde el generador ni desde `ReiniciarNivel()`; lo administra el controlador de partida.

No mezcles la lógica de generación dentro de `GameController`. El generador pertenece a `Core` y no debe conocer botones, señales o escenas.

### Pruebas obligatorias

1. Cada nivel crea exactamente dos tubos vacíos.
2. El total de tubos es `cantidad de colores + 2`.
3. Cada color aparece exactamente cuatro veces.
4. Ningún tubo supera cuatro capas.
5. La reconstrucción con el mismo nivel y semilla produce el mismo tablero.
6. Reiniciar no modifica el tiempo acumulado.
7. Invertir la secuencia de movimientos de desordenamiento conduce a un tablero resuelto.
8. La generación con diferentes semillas produce variaciones sin depender del estado visual de Godot.

## Récords

### `Record.cs`

Representar un registro con iniciales, nivel y tiempo, además del enlace al siguiente `Record` si se usa como nodo de la lista de récords. Validar los datos al crear o registrar el resultado.

### `RecordList.cs`

Implementar la lista enlazada de récords sin `List<Record>` ni arreglos.

Funciones necesarias:
- Insertar en el lugar correcto, ordenando primero por nivel descendente y luego por tiempo ascendente.
- Informar si un resultado entraría al Top 10.
- Mantener como máximo diez nodos; al exceder el límite, desconectar el último.
- Recorrer los registros para mostrarlos o guardarlos.

La persistencia en `user://records.txt` y la lectura de la plantilla `Data/Records.txt` pueden integrarse desde un controlador de Godot usando `FileAccess`; mantener la estructura lógica de récords enlazada.

## Pruebas antes de pasar a la interfaz

Crear pruebas o verificaciones pequeñas para confirmar:
- Insertar cinco capas en un tubo deja cuatro y rechaza la quinta.
- Retirar una capa reduce el contador y actualiza la cima.
- Contar grupo devuelve el tamaño correcto y no cambia el tubo.
- Tubo completo de un solo color es puro; incompleto o mezclado no lo es.
- Movimiento a un tubo vacío y a uno con la cima del mismo color funciona.
- Movimiento hacia otro color, al mismo tubo o hacia uno lleno no altera el tablero.
- Movimiento con menos espacio que capas consecutivas solo traslada las que caben.
- Buscar posiciones inexistentes devuelve `null`.

## Más adelante: Godot e interfaz

Una vez validado `Core`, faltan las escenas y controladores descritos en la ruta: `Presentation`, `Demo`, `Records`, `Game`, `Tube` y `GameOver`; carrusel de cinco segundos; créditos; interacción con tubos; temporizador de 120 segundos; Game Over; selección visual de iniciales; carga y guardado de récords. Los controladores en `Scripts` deben llamar al motor y mostrar sus resultados, no implementar por su cuenta las reglas del tablero.

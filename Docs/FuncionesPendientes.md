# Estado del proyecto y funciones pendientes

## Resumen: que tenemos

El repositorio contiene un proyecto Godot .NET llamado **WaterSortArcade**, con C# como lenguaje de la logica. La escena principal actual es `Scenes/main.tscn` y carga un `MainController` vacio; por tanto, la interfaz y el flujo de juego todavia no estan implementados.

En `Core` ya se comenzo el modelo con estructuras enlazadas propias:

- `NodeColor` representa una capa de color y su enlace a la siguiente.
- `Tube` guarda las capas de un tubo; la cabeza de la lista es la cima. La capacidad es cuatro.
- `NodeTube` enlaza los tubos del tablero.
- `ListaEnlazadaTubos` guarda los tubos sin usar `List<T>` ni arreglos.
- `WaterSortGame` contiene metodos para administrar tubos, validar movimientos y comprobar victoria o bloqueo; aun falta conectarlo con la carga de niveles y completar/pruebar el reinicio.
- `LevelGenerator` es codigo del plan anterior basado en semillas. No representa la solucion final y tiene metodos incompletos. Su destino se explica en la seccion de niveles.

La capa visual de Godot solo debera representar estos objetos. No almacenara una copia paralela de tubos o capas.

## Decisiones que guian el trabajo

1. El nombre del producto es **WaterSortArcade**.
2. Los tubos del tablero se guardan en `ListaEnlazadaTubos`; cada tubo conserva su propia lista de capas. No se reemplazara por `SimpleLinkedList<T>`.
3. Los niveles seran predefinidos, elegidos por numero mediante `Niveles.CrearNivel(int nivel)`. No se usaran semillas ni tableros aleatorios.
4. Cada nivel tendra una solucion conocida. Se puede escribir directamente su configuracion o partir de un tablero resuelto y ejecutar una secuencia fija de movimientos inversos; nunca se elegiran esos movimientos al azar.
5. Cada color tiene cuatro capas y se proponen dos tubos vacios: total de tubos = cantidad de colores + 2.
6. `Core` no dependera de Godot. Scripts y escenas consultaran al motor y mostraran el resultado.
7. No usar arreglos ni colecciones predefinidas para almacenar tubos, capas o records.

## Estructura estandar de los doce niveles

La hoja de ruta define los niveles iniciales y una progresion creciente. Para completar los doce metodos de la plantilla, se propone continuar esa progresion por parejas y llegar hasta siete colores; confirma este detalle con el equipo/profesor si la tabla de la consigna especifica otra cosa:

| Nivel | Colores | Tubos totales | Tubos vacios |
|---|---:|---:|---:|
| 1-2 | 2 | 4 | 2 |
| 3-4 | 3 | 5 | 2 |
| 5-6 | 4 | 6 | 2 |
| 7-8 | 5 | 7 | 2 |
| 9-10 | 6 | 8 | 2 |
| 11-12 | 7 | 9 | 2 |

La tabla define el tamano, no el tablero mezclado final. Cada nivel necesita su propia disposicion fija y debe empezar sin estar resuelto.

## Que hacer con `LevelGenerator.cs`

`LevelGenerator` pertenece al diseno anterior: recibe una semilla y pretendia generar/reconstruir tableros. **No sera el selector de niveles y no se debe conectar a la partida.** La clase nueva `Niveles` sera la responsable de seleccionar los doce tableros fijos.

Al completar la plantilla `Niveles.cs`:

1. Revisar si `CrearEstadoResuelto`, la conversion de colores o el calculo de tubos son ayudas utiles para todos los niveles. Si se reutilizan, moverlas a `Niveles` como metodos compartidos apropiados.
2. Escribir en cada nivel una configuracion o secuencia inversa especifica, fija y comprobable.
3. Eliminar `Generar(nivel, semilla)`, `Reconstruir(nivel, semilla)` y `Desordenar(..., semilla)`; no sustituirlos por otra semilla.
4. Conservar `MovimientoInversoValido` solo si se usa para comprobar las secuencias fijas. Si no se usa, retirar `LevelGenerator.cs` una vez que ninguna otra clase dependa de el.
5. Confirmar que el proyecto compila tras retirar las funciones incompletas. Actualmente `Generar` no tiene una ruta que devuelva un tablero.

## Siguiente trabajo, en orden

### 1. Terminar niveles y motor

- Completar cada metodo `CrearNivel1` a `CrearNivel12` de la plantilla en `Core/Niveles.cs`.
- En cada nivel, crear la cantidad de tubos indicada, llenar exactamente cuatro capas por cada color y dejar dos tubos vacios.
- Asegurar que la disposicion no este resuelta y verificar una secuencia legal que resuelva el tablero.
- Hacer que `WaterSortGame` cargue el nivel numerado y reinicie recreando ese mismo nivel. El reinicio del tablero no debe cambiar el reloj.
- Probar movimientos permitidos y rechazados, victoria, bloqueo, indices invalidos y reinicio determinista.

### 2. Construir la pantalla jugable

Crear `Game.tscn`, `Tube.tscn`, `GameController.cs` y `TubeView.cs`. Al seleccionar tubos, el controlador llama a `WaterSortGame`; el motor hace el movimiento y la vista vuelve a dibujar el estado. No manipular nodos de color desde la interfaz.

### 3. Construir el carrusel arcade

Crear las pantallas de Presentacion, Demo y Records y cambiar entre ellas cada cinco segundos. Centralizar creditos: C agrega uno; S inicia solo si hay credito y consume uno.

### 4. Implementar tiempo y fin de partida

Agregar dos minutos por nivel, cronometro total, avance al ganar y Game Over al agotarse el tiempo. Reiniciar por bloqueo conserva el tiempo del nivel; al avanzar, el tiempo del nivel vuelve a cero y el tiempo total se conserva.

### 5. Implementar records

Crear `Record` y una lista enlazada Top 10, ordenar por nivel descendente y tiempo ascendente, seleccionar tres caracteres en pantalla y persistir datos en `user://records.txt`. La plantilla inicial puede estar en `Data/Records.txt`.

### 6. Documentar, probar y exportar

Completar manuales, probar el juego completo, exportar para Windows y probar el ejecutable sin abrir Godot ni Visual Studio. Usar audio original o con licencia compatible; no distribuir musica comercial sin permiso.

## Pruebas del nucleo que faltan

- Un tubo acepta cuatro capas y rechaza la quinta.
- Retirar una capa actualiza cima y contador; contar un grupo no altera el tubo.
- Solo un tubo lleno de un color es completo y puro.
- Se permite mover hacia un tubo vacio o del mismo color; no hacia un color distinto, el mismo tubo o un tubo lleno.
- Si el destino no tiene espacio para todo el grupo, solo se mueve lo que cabe.
- Posiciones inexistentes devuelven `null` y un movimiento rechazado no modifica el tablero.
- Los doce niveles respetan la tabla, son reproducibles, no empiezan resueltos y tienen una solucion legal.

## Records: responsabilidades pendientes

`Record.cs` representara iniciales, nivel y tiempo, y el enlace al siguiente registro. `RecordList.cs` insertara ordenadamente, informara si un resultado entra en el Top 10, limitara la lista a diez nodos y permitira recorrerla para mostrar/guardar. No usar arreglos ni `List<Record>`.

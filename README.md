# Proyecto: Water_Sort

- [Proyecto: Water\_Sort](#proyecto-water_sort)
  - [Contexto sobre los aspectos del juego.](#contexto-sobre-los-aspectos-del-juego)
    - [Recibimiento:](#recibimiento)
    - [Adicional al recibimiento:](#adicional-al-recibimiento)
    - [Cuando termine la experiencia:](#cuando-termine-la-experiencia)
  - [Descripcion del juego (Aspectos logicos)](#descripcion-del-juego-aspectos-logicos)
    - [Reglas del Juego y Arquitectura.](#reglas-del-juego-y-arquitectura)
---


Se le ha asignado a este equipo una importante labor, para entretenar a las masas se debera desarrollar un juego estilo arcade basado en el intrigante juego de logica _Water Sort_.

Juego que deberan programar utilizando el lenguaje de extrella de Microsoft *C#*, aprovechando sus capacidas para el desarollo de videojuegos (esto gracias a que es un lenguaje principalmente basado en la Programacion Orientada a Objetos).

Nuestro objetivo sera crear una experiencia divertida, desafiante y dinamica que capture la esencia de los juegos estilo _Arcade_.



## Contexto sobre los aspectos del juego.

### Recibimiento:

Cuando el juego inicie debe se le mostrara al usuario una pantalla de prensentacion con el nombre del juego. Tras unos instantes, la pantalla de inicio mostrara otra con un juego de muestra, como una animacion sobre los tubos de colores  que se debe presentar de manera clara y actractiva. 

Luego de esta presentacion se mostrara una lista de los 10 Records con los niveles mas altos alcanzados. La clasica pantalla de los mas habilidosos con 3 caractes que cada uno puso cuando termino su partida y el tiempo que lograron.

### Adicional al recibimiento:

* Aparecer las pantallas "Insert Coin" que cambiara a "Press Start" si se presiona la tecla 'C', lo cual otorgara (1) Credito. Se ortogaran tantos creditos como veces se presion 'C'.
  
* Hacer que aparezca la cantidad de creditos.
* Eso pantalla debe cambiar cada 5 segundos.
* El movimiento entre las 3 pantallas se interrumpen si el usuario presiona 'S', para iniciar el juego. Recuerda que si presiona s debe descontar un coin.

### Cuando termine la experiencia:

Al finalizar el juego debera aparecer la mitica frase del Game Over y el numero alcanzado, si este numero es suficientemente alto  para entrar en la tabla de records se le pedira al usuario 3 caracteres (A-Z, 0-9) para ser incluido en la lista, de lo contrario volvera al carrusel.

Nota: los caracteres no deben ser introducidos por teclado sino que deben ser seleccionados uno por uno en pantalla.

## Descripcion del juego (Aspectos logicos)


Se trata de un puzzle logico que implementaran en _C#_ basado en listas enlazadas simples implementadas desde cero (es decir, estrucuturas creadas por nosotros).

El juego agrupa bloques o capas de colores en tubos de igual capacidad hasta que en cada tubo contenga un solo color o queda vacío, moviendo grupos  consecutivos del mismo color desde la cima hacia tubos vacios o del mismo tono, sobre niveles generados en orden inverso para asegurar su resolucion.

### Reglas del Juego y Arquitectura.

* Modelo y estructura de Datos: Cada tubo funciona como una lista enlaza simple donde la cabeza representa la cima del tubo, permitiendo acceder unicamente al bloque o capa superior.
  
* Traslado en bloque consecutivo: Al mover un color desde el tubo de origen hacia un tubo de destino valido (Vacio o con el mismo color en la cima) se dezplazan en una misma jugada todos los bloques identicos consecutivos que esten en la cima del origen, hasta donde permita el espacio libre del destino. Si un tubo destino no es valido no se realizara ningun movimiento hacia este.
* Reglas de diseño y proporcionalidad: El tablero sigue la relacion TotalDeTubos = NumeroDeColores + TubosVacios, se sugiere dos tubos iniciales para maniobrar, manteniendo una capacidad maxima uniforme por tubo igual a la cantidad de bloques de cada color. La capacidad de cada tubo es siempre 4.
* Transicion del nivel al ganar: Si se dispara la condicion de victoria por puzzle resuelto en un nivel se pasa a uno nuevo donde se sube la dificultad y el tiempo vuelve a cero.
* Generacion por diseño inverso: Los niveles se construyen a partir de estado ordenados aplicando movimientos hacia atras para garantizar la resolubilidad del tablero.
* Control de estado del tablero: Tras cada movimiento, el motor evalua si un tubo quedo completo y puro, si se alcanzo la victoria al tener  todos los tubos puros o vacios, o si el tablero cayo en un bloqueo sin movimientos legales disponibles; si hay un bloqueo se debe indicar el nivel y el jugador debe poder reiniciar el mismo, el tiempo no se reinicia.
* Tiempo: Todos los niveles tienen dos minutos para ser completados de lo contrario Game Over.
* Ambientacion Musical y Efectos de sonido de sonido(Si es posible): El juego debe incorporar musica de fondo de Black Sabbaht Reproduciendose en bucle continuo.
* No utilizar estrucuturas predefinidas del lenguaje como(System.colletions o System.Colletion.Generics). Ademas es importante validar los datos ingresados por el usuario.
---




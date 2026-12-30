#nullable enable //Avisa que puede haber valores que sean nulos.

// Aqui estoy creando un espacio de nombre para que los otros archivos sepan que
// estas clases existen cuando use (using) ademas se le añade .core como 
// recomendacion del editor para que sea mas facil ubicarlo para otros programadores.

namespace WaterSortArcade.Core;

public class NodeColor //Nombre de la clase
{
    // Tipo de estructura que asigna valores mediante nombres predefinidos.
    public enum Colores
    {
        Rojo,   // 0 por defecto y asi en adelante.
        Verde,
        Azul,
        Amarillo,
        Marron,     
        Negro,
        Blanco
    }


    public NodeColor? Siguiente { get; set; } //Se utiliza el ? para indicar que puede ser nulo.
    public Colores Color { get; } //Ponemos el get para indicar que solo se puede obtener.

    public NodeColor(Colores color) //Este es el constructor de esta clase
    {
        Color = color;
        Siguiente = null;  // por defecto
    }
}


#nullable enable

using System;

namespace WaterSortArcade.Core;

public class Tube
{
    private const int CAPACIDAD_MAXIMA = 4; // Cada tubo admite como máximo cuatro capas.

    public NodeColor? CapaSuperior { get; private set; } //Cabecera de la lista (es privada para que solo nosotros podamos modificarlo dentro de la clase)

    private int Contador; //El contador de colores que tiene

    public Tube()
    {
        CapaSuperior = null;
        Contador = 0; //Constructor vacio
    }


    public bool InsertarCapaEnLaCima(NodeColor.Colores color) //Metodo para insertar al principio
    {
        if (Contador < CAPACIDAD_MAXIMA)
        {
            NodeColor Capa = new NodeColor(color);

            Capa.Siguiente = CapaSuperior;

            CapaSuperior = Capa;

            Contador ++; //Insercion al inicio.

            return true;
        }
        else
        {
            return false;
        }
    }

    // Retira y devuelve el color de la capa superior, o null si el tubo está vacío.

    public NodeColor.Colores? RetirarCapaSuperior()
    {
        NodeColor? capaRetirada = CapaSuperior;

        if (capaRetirada is null)
        {
            return null;   //Si es null entonces devuelve null sino se ejecutura lo siguiente:
        }

        CapaSuperior = capaRetirada.Siguiente;
        capaRetirada.Siguiente = null;
        Contador--;   // Como ya el objeto no se utiliza el recolector de basura de c# lo borra.
        return capaRetirada.Color;
    }

    public NodeColor.Colores? ConsultarColorSuperior() //Metodo para ver cual es el color que esta en la cima.
    {
        if (CapaSuperior != null)
        {
            return CapaSuperior.Color;
        }
        else
        {
            return null;
        }
    }

    public bool EstaVacio() //Metodo que devuelve un valor booleano para indicar si el tubo esta vacio.
    {
        return CapaSuperior is null;  //Operacion que devuelve un boleano
    }

    public int CantidadCapas() //Metodo para saber cuantas capas tiene
    {
        return Contador;
    }

    public bool EstaLLeno()
    {
        return Contador == CAPACIDAD_MAXIMA; //Esta operacion deuelve un booleano
    }

    public NodeColor? DevolverNodo(int pos) //Esta funcion devolvera el nodo                        
    {                                       //Dada una determinada posicion
        if (pos > 0 && pos <= Contador)
        {

            NodeColor? Actual = CapaSuperior;
            int PositionActual = 1;
            while (PositionActual != pos)
            {
                Actual = Actual!.Siguiente;
                PositionActual++;
            }
            return Actual;
        }
        else
        {
            return null;
        }
    }

    //La siguiente funcion nos permitira saber cuantas capas seguidas hay del mismo color
    public int CapasSeguidasIguales()
    {
        NodeColor? Actual = CapaSuperior;
        int capas = 0;
        if (Actual != null)
        {
            NodeColor.Colores color = Actual.Color;
            

            while (Actual != null && Actual.Color == color)
            {
                capas++;
                Actual = Actual.Siguiente;
            }

            return capas;
        }
        else
        {
            return capas;
        }
    }

    public bool EstaCompleto() //Indica si el tubo esta resuelto
    {
        return CAPACIDAD_MAXIMA == CapasSeguidasIguales();
    }

    public bool TransferirCapasA(Tube? destino)
    {
        // Se rechaza si el destino es nulo, es el mismo tubo, el origen esta vacio o el destino esta lleno
        if (destino is null || ReferenceEquals(this, destino) || EstaVacio() || destino.EstaLLeno())
        {
            return false;
        }

        // El color se guarda antes de mover para compararlo y pasarlo al destino.
        NodeColor.Colores colorMover = CapaSuperior!.Color;
        NodeColor.Colores? colorSuperiorDestino = destino.ConsultarColorSuperior();

        // El destino debe estar vacío o tener arriba el mismo color.
        if (colorSuperiorDestino.HasValue && colorSuperiorDestino != colorMover)
        {
            return false;
        }

        // Se evaluan cuantas capas consecutivas del mismo color hay en origen
        int capasConsecutivas = CapasSeguidasIguales();

        // Se calula la capacidad del destino y se elije la cantidad menor.
        int espaciosLibres = CAPACIDAD_MAXIMA - destino.Contador;
        int cantidadAMover = Math.Min(capasConsecutivas, espaciosLibres);

        // Repetimos el movimiento de eliminar capas.
        for (int i = 0; i < cantidadAMover; i++)
        {
            RetirarCapaSuperior();
            destino.InsertarCapaEnLaCima(colorMover);
        }

        // Esta operacion devuelve true si se movio al menos una capa.
        return cantidadAMover > 0;
    }



}

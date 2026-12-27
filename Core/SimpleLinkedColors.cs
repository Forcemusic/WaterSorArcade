
#nullable enable

using System;

namespace WaterSortArcade.Core;

public class SimpleLinkedColors
{
    public NodeColor? Cabecera { get; private set; } //Cabecera de la lista (es privada para que solo nosotros podamos modificarlo

    public int Contador { get; private set; } //Contador de elementos

    public SimpleLinkedColors()
    {
        Cabecera = null;
        Contador = 0; //Constructor vaci
    }

    public void InsercionAlInicio(NodeColor.Colores color) //Metodo para insertar al principio
    {
        NodeColor Capa = new NodeColor(color);

        Capa.Siguiente = Cabecera;

        Cabecera = Capa;

        Contador += 1;
    }

    public void InsercionAlFinal(NodeColor.Colores color) //Metodo para insertar al final de la lista
    {
        NodeColor Capa = new NodeColor(color);
        NodeColor? Actual = Cabecera;

       if (Actual != null)
       {
            while (Actual.Siguiente != null)
            {
                Actual = Actual.Siguiente;
            }

            Actual.Siguiente = Capa;
       } else
       {

            Cabecera = Capa;
       }

        
        Contador += 1;
    }

    public NodeColor? BuscarPrimero(NodeColor.Colores color) //Metodo que devuelve el primer nodo encontrado de cierto color.
    {
        NodeColor? Actual = Cabecera;

        while (Actual != null)
        {
            if (Actual.Color == color)
            {
                return Actual;
            }
            Actual = Actual.Siguiente;
        }

        return null;
    }

    public bool EliminarPrimero(NodeColor.Colores color)
    {
        NodeColor? Actual = Cabecera;
        NodeColor? Anterior = null;

        while (Actual != null)
        {
            if (Actual.Color == color)
            {
                if (Anterior == null)
                {
                    Cabecera = Actual.Siguiente;
                }
                else
                {
                    Anterior.Siguiente = Actual.Siguiente;
                }
                Contador -= 1;
                return true; //Esto garantiza que no se borren los demas
            }
            
            Anterior = Actual;
            Actual = Actual.Siguiente;
        }
        return false;
    }

    public void Mostrar()
    {
       NodeColor? Actual = Cabecera;
       while(Actual != null)
       {
            Console.WriteLine(Actual.Color);
            Actual = Actual.Siguiente;
       }

        
        Console.WriteLine("contador: " + Contador);
    }

    public NodeColor? EliminarPrimero() {
        NodeColor? actual = Cabecera;

        if (actual != null)
        {
            Cabecera = actual.Siguiente;
            actual.Siguiente = null;
            Contador--;
        }

        

        return actual;
    } 

    public bool EstaVacia()
    {
        if (Cabecera != null)
        {
            return true;
        } else
        {
            return false;
        }
    }
}
#nullable enable

using System;

namespace WaterSortArcade.Core;

public class ListaEnlazadaTubos
{


    public NodeTube? Cabecera { get; private set; }

    public int Contador { get; private set; }

    public ListaEnlazadaTubos()
    {
        Cabecera = null;
        Contador = 0;
    }

    public void InsercionAlInicio(Tube tubo) // Inserta un tubo como primer elemento del tablero.
    {
        NodeTube nuevoNodo = new NodeTube(tubo);
        nuevoNodo.Siguiente = Cabecera;
        Cabecera = nuevoNodo;
        Contador++;
    }

    public void InsercionAlFinal(Tube tubo) //Metodo para insertar al final de la lista
    {
        NodeTube Capa = new NodeTube(tubo);
        NodeTube? Actual = Cabecera;

        if (Actual != null)
        {
            while (Actual.Siguiente != null)
            {
                Actual = Actual.Siguiente;
            }

            Actual.Siguiente = Capa;
        }
        else
        {

            Cabecera = Capa;
        }


        Contador += 1;
    }

    //Devuelve el tubo en la posición indicada, numerada desde 1; devuelve null si no existe.
    public Tube? DevolverTubo(int posicion)
    {
        if ((posicion < 1 || posicion > Contador) || Cabecera == null) //Comprobamos que este en el rango indicado
        {
            return null;
        }

        NodeTube? actual = Cabecera;
        for (int i = 1; i < posicion; i++)
        {
            actual = actual!.Siguiente; //El operador (!) lo use para que no me saltara la advertencia de nul otra vez.
        }

        return actual!.Tubo;
    }

    public bool EstaVacio() //Metodo para saber si el tubo esta vacio
    {
        if (Cabecera== null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void mostrar()
    {
        NodeTube? Actual = Cabecera;

        while (Actual != null)
        {
            Actual.Tubo.mostrar();
            Actual = Actual.Siguiente;
        }
    }


}
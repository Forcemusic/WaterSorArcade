#nullable enable

using System;

namespace WaterSortArcade.Core;

//Esta clase contiene funciones esenciales que se usaran para la creacion de niveles.
public class Aux
{
    private const int CAPACIDAD_MAXIMA = 4;

    //Esta funcion se usa para obtener la cantidad de colores segun el nivel.
    public static int ObtenerCantidadColores(int nivel)
    {
        if(nivel < 13)
        {
            return (nivel / 2) + (nivel % 2) + 1;

        } else
        {
            return 7;
        }
    }


    //Esta funcion devolvera un color dependiendo del indice
    public static NodeColor.Colores ObtenerColor(int indice)
    {
        switch (indice)
        {
            case 1:
                return NodeColor.Colores.Rojo;
            case 2:
                return NodeColor.Colores.Verde;
            case 3:
                return NodeColor.Colores.Azul;
            case 4:
                return NodeColor.Colores.Amarillo;
            case 5:
                return NodeColor.Colores.Marron;
            case 6:
                return NodeColor.Colores.Negro;
            case 7:
                return NodeColor.Colores.Blanco;
            default:
                throw new ArgumentOutOfRangeException(nameof(indice), "El indice no corresponde a un valor valido.");
        }
    }

 
    // cantidad de tubos = cantidad de colores + dos tubos vacíos.
    public static int ObtenerCantidadTubos(int nivel)
    {
        return ObtenerCantidadColores(nivel) + 2;
    }



    //Esta funcion se encarga de poder lograr crear un estado resuelto que se reinvertira 
    //En la creacion de nivele.
    public static ListaEnlazadaTubos CrearEstadoResuelto(int cantidadColores)
    {
        ListaEnlazadaTubos ListaTubos = new ListaEnlazadaTubos();
        Tube tubo;
        for (int i = 0; i < cantidadColores; i++)
        {
             tubo = new Tube();

            for (int j = 0; j < CAPACIDAD_MAXIMA; j++)
            {
                tubo.InsertarCapaEnLaCima(ObtenerColor(i+1));
            }
            ListaTubos.InsercionAlFinal(tubo);
        }

        tubo = new Tube();
        ListaTubos.InsercionAlFinal(tubo);
        tubo = new Tube();
        ListaTubos.InsercionAlFinal(tubo);

        return ListaTubos;

    }

    // Valida que mover una capa inversa produzca un estado que pueda deshacerse
    // con una jugada normal, la cual transfiere el grupo superior completo.
    public static bool MovimientoInversoValido(
        Tube? origen,
        Tube? destino,
        NodeColor.Colores colorEsperado)
    {
        if (origen is null || destino is null || ReferenceEquals(origen, destino) ||
            origen.EstaVacio() || destino.EstaLLeno() ||
            origen.ConsultarColorSuperior() != colorEsperado ||
            destino.ConsultarColorSuperior() == colorEsperado)
        {
            return false;
        }

        // Al deshacer, el destino sera el origen actual. Debe estar vacio tras retirar
        // la capa o tener el mismo color arriba para aceptar la capa de vuelta.
        NodeColor? capaDebajoDelOrigen = origen.DevolverNodo(2);
        return capaDebajoDelOrigen is null || capaDebajoDelOrigen.Color == colorEsperado;
    }
  
}

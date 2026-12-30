#nullable enable

using System;

namespace WaterSortArcade.Core;

//Esta clase corresponde a la generacion de niveles.
public static class Niveles
{
    //Este swith se encarga de llamar a la creacion de niveles correspondientes segun el nivel.
    public static ListaEnlazadaTubos CrearNivel(int nivel)
    {
        return nivel switch
        {
            1 => CrearNivel1(),
            2 => CrearNivel2(),
            3 => CrearNivel3(),
            4 => CrearNivel4(),
            5 => CrearNivel5(),
            6 => CrearNivel6(),
            7 => CrearNivel7(),
            8 => CrearNivel8(),
            9 => CrearNivel9(),
            10 => CrearNivel10(),
            11 => CrearNivel11(),
            12 => CrearNivel12(),
            _ => throw new ArgumentOutOfRangeException(nameof(nivel), nivel, "El nivel debe estar entre 1 y 12.")
        };
    }

    // Nivel 1: Verde: 2→3; Rojo: 1→2.
    private static ListaEnlazadaTubos CrearNivel1()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(1));
        MoverCapaInversa(Tubos, 2, 3, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        return Tubos;
    }

    // Nivel 2: Verde: 2→3; Rojo: 1→4; Rojo: 1→2.
    private static ListaEnlazadaTubos CrearNivel2()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(2));
        MoverCapaInversa(Tubos, 2, 3, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 4, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        return Tubos;
    }

    // Nivel 3: Verde: 2→4; Rojo: 1→2; Azul: 3→1.
    private static ListaEnlazadaTubos CrearNivel3()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(3));
        MoverCapaInversa(Tubos, 2, 4, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        return Tubos;
    }

    // Nivel 4: Verde: 2→4; Rojo: 1→2; Rojo: 1→5; Azul: 3→1.
    private static ListaEnlazadaTubos CrearNivel4()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(4));
        MoverCapaInversa(Tubos, 2, 4, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 1, 5, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        return Tubos;
    }

    // Nivel 5: Verde: 2→5; Rojo: 1→2; Azul: 3→1; Amarillo: 4→3.
    private static ListaEnlazadaTubos CrearNivel5()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(5));
        MoverCapaInversa(Tubos, 2, 5, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 4, 3, Aux.ObtenerColor(4));
        return Tubos;
    }

    // Nivel 6: Verde: 2→5; Rojo: 1→2; Rojo: 1→6; Azul: 3→1; Amarillo: 4→3.
    private static ListaEnlazadaTubos CrearNivel6()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(6));
        MoverCapaInversa(Tubos, 2, 5, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 1, 6, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 4, 3, Aux.ObtenerColor(4));
        return Tubos;
    }

    // Nivel 7: Verde: 2→6; Rojo: 1→2; Azul: 3→1; Amarillo: 4→3; Marron: 5→4.
    private static ListaEnlazadaTubos CrearNivel7()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(7));
        MoverCapaInversa(Tubos, 2, 6, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 4, 3, Aux.ObtenerColor(4));
        MoverCapaInversa(Tubos, 5, 4, Aux.ObtenerColor(5));
        return Tubos;
    }

    // Nivel 8: Verde: 2→6; Rojo: 1→2; Azul: 3→7; Azul: 3→1; Amarillo: 4→3; Marron: 5→4.
    private static ListaEnlazadaTubos CrearNivel8()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(8));
        MoverCapaInversa(Tubos, 2, 6, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 7, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 4, 3, Aux.ObtenerColor(4));
        MoverCapaInversa(Tubos, 5, 4, Aux.ObtenerColor(5));
        return Tubos;
    }

    // Nivel 9: Verde: 2→7; Rojo: 1→2; Azul: 3→1; Amarillo: 4→3; Marron: 5→4; Negro: 6→5.
    private static ListaEnlazadaTubos CrearNivel9()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(9));
        MoverCapaInversa(Tubos, 2, 7, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 4, 3, Aux.ObtenerColor(4));
        MoverCapaInversa(Tubos, 5, 4, Aux.ObtenerColor(5));
        MoverCapaInversa(Tubos, 6, 5, Aux.ObtenerColor(6));
        return Tubos;
    }

    // Nivel 10: Verde: 2→7; Rojo: 1→2; Azul: 3→8; Azul: 3→1; Amarillo: 4→3; Marron: 5→4; Negro: 6→5.
    private static ListaEnlazadaTubos CrearNivel10()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(10));
        MoverCapaInversa(Tubos, 2, 7, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 8, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 4, 3, Aux.ObtenerColor(4));
        MoverCapaInversa(Tubos, 5, 4, Aux.ObtenerColor(5));
        MoverCapaInversa(Tubos, 6, 5, Aux.ObtenerColor(6));
        return Tubos;
    }

    // Nivel 11: Verde: 2→8; Rojo: 1→2; Azul: 3→1; Amarillo: 4→3; Marron: 5→4; Negro: 6→5; Blanco: 7→6.
    private static ListaEnlazadaTubos CrearNivel11()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(11));
        MoverCapaInversa(Tubos, 2, 8, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 4, 3, Aux.ObtenerColor(4));
        MoverCapaInversa(Tubos, 5, 4, Aux.ObtenerColor(5));
        MoverCapaInversa(Tubos, 6, 5, Aux.ObtenerColor(6));
        MoverCapaInversa(Tubos, 7, 6, Aux.ObtenerColor(7));
        return Tubos;
    }

    // Nivel 12: Verde: 2→8; Rojo: 1→2; Azul: 3→9; Azul: 3→1; Amarillo: 4→3; Marron: 5→9; Negro: 6→5; Blanco: 7→6.
    private static ListaEnlazadaTubos CrearNivel12()
    {
        ListaEnlazadaTubos Tubos = Aux.CrearEstadoResuelto(Aux.ObtenerCantidadColores(12));
        MoverCapaInversa(Tubos, 2, 8, Aux.ObtenerColor(2));
        MoverCapaInversa(Tubos, 1, 2, Aux.ObtenerColor(1));
        MoverCapaInversa(Tubos, 3, 9, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 3, 1, Aux.ObtenerColor(3));
        MoverCapaInversa(Tubos, 4, 3, Aux.ObtenerColor(4));
        MoverCapaInversa(Tubos, 5, 9, Aux.ObtenerColor(5));
        MoverCapaInversa(Tubos, 6, 5, Aux.ObtenerColor(6));
        MoverCapaInversa(Tubos, 7, 6, Aux.ObtenerColor(7));
        return Tubos;
    }

    private static void MoverCapaInversa(
        ListaEnlazadaTubos tubos,
        int posicionOrigen,
        int posicionDestino,
        NodeColor.Colores colorEsperado)
    {
        Tube? origen = tubos.DevolverTubo(posicionOrigen);
        Tube? destino = tubos.DevolverTubo(posicionDestino);

        if (!Aux.MovimientoInversoValido(origen, destino, colorEsperado))
        {
            throw new InvalidOperationException("La secuencia fija contiene un movimiento inverso no valido.");
        }

        origen!.RetirarCapaSuperior();
        if (!destino!.InsertarCapaEnLaCima(colorEsperado))
        {
            throw new InvalidOperationException("No se pudo aplicar el movimiento inverso del nivel.");
        }
    }

}

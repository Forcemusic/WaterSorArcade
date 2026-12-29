#nullable enable


namespace WaterSortArcade.Core;

// Coordina las reglas del tablero usando la lista enlazada de tubos.

public class WaterSortGame
{
    private readonly ListaEnlazadaTubos tubos;

    public WaterSortGame()
    {
        tubos = new ListaEnlazadaTubos(); // Aqui se crea la lista de tubos del juego.
    } 

    public void AgregarTubo(Tube tubo)
    {
        tubos.InsercionAlInicio(tubo); // Aqui se ingresa un tubo para el juego.
    }

   
    public Tube? ObtenerTubo(int posicion) //Esta funcion devolvera un tubo para futuros usos
    {
        return tubos.DevolverTubo(posicion);
    }

     // la siguiente funcion valida un movimiento y si se logra efecturar entonces devolvera true
    public bool IntentarMovimiento(int posicionOrigen, int posicionDestino)
    {
        bool val = posicionDestino < 1 || posicionDestino > tubos.Contador || tubos.EstaVacio();
        val = val || posicionOrigen < 1 || posicionOrigen > tubos.Contador || posicionOrigen == posicionDestino;

        if (val)
        {
            return false;
        }

        Tube? origen = tubos.DevolverTubo(posicionOrigen);

        return origen!.TransferirCapasA(tubos.DevolverTubo(posicionDestino));
    }

    public bool EstaGanado()
    {
        Tube? actual;
        bool gano = true;
        for (int i = 0; i < tubos.Contador; i++)
        {
            actual = tubos.DevolverTubo(i+1);
            if (!(actual!.EstaVacio() || actual.EstaCompleto()))
            {
                gano = false;
            }
        }

        return gano;

    }

    
    public bool EstaBloqueado()
    {
        if (EstaGanado())
        {
            return false;
        }


        Tube? Transferidor;
        Tube? recibidor;

        bool bloqueado = true;

        for (int i = 0; i < tubos.Contador-1; i++)
        {
            Transferidor = tubos.DevolverTubo(i + 1);
            for (int j = 1; j < tubos.Contador; j++)
            {
                recibidor = tubos.DevolverTubo(j + 1);

                if (MovimientoValido(Transferidor, recibidor) || MovimientoValido(recibidor, Transferidor))
                {
                    bloqueado = false;
                }
            }
        }

        return bloqueado;

    }

    /// <summary>
    /// Reconstruye el tablero original del nivel.
    /// Consejo: cuando exista LevelGenerator, conserva el nivel y la semilla inicial
    /// y solicita generar de nuevo ese mismo tablero. El tiempo de partida no se reinicia aquí.
    /// </summary>
    

    public void ReiniciarNivel()
    {
        
    }



    public bool MovimientoValido(Tube? origen, Tube? destino)
    {
        // Se rechaza si el destino es nulo, es el mismo tubo, el origen esta vacio o el destino esta lleno
        if (origen is null || destino is null || ReferenceEquals(origen, destino) || origen.EstaVacio() || destino.EstaLLeno())
        {
            return false;
        }

        // El color se guarda antes de mover para compararlo y pasarlo al destino.
        NodeColor.Colores? colorMover = origen.ConsultarColorSuperior();
        NodeColor.Colores? colorSuperiorDestino = destino.ConsultarColorSuperior();

        // El destino debe estar vacío o tener arriba el mismo color.
        if (colorSuperiorDestino.HasValue && colorSuperiorDestino != colorMover)
        {
            return false;
        }

        return true;
    }
}



#nullable enable


namespace WaterSortArcade.Core;

// Coordina las reglas del tablero usando la lista enlazada de tubos.
// Con el diseño de 12 niveles fijos, recibirá la lista creada por Niveles.CrearNivel(nivel).
// Al integrar esa carga, tubos ya no podrá permanecer readonly si se reemplaza la lista completa.
public class WaterSortGame
{
    private  ListaEnlazadaTubos tubos;
    private int nivel;

    public WaterSortGame(int Nivel)
    {
        nivel = Nivel;
        tubos = Niveles.CrearNivel(nivel); // Aqui se crea la lista de tubos del juego.
    } // Nota creo que lo mas correspondiente seria llamar desde el constructor a la creacion de niveles para que tengamos un nivel de una vez y asi pueda permanecer readonly aunque no se como hariamos con reiniciar nivel.

    // Agrega un tubo al tablero actual. 
    public void AgregarTubo(Tube tubo)
    {
        tubos.InsercionAlFinal(tubo); // Aqui se ingresa un tubo para el juego.
    }

   
    // Devuelve el tubo de la posición solicitada; las posiciones comienzan en 1.
    public Tube? ObtenerTubo(int posicion)
    {
        return tubos.DevolverTubo(posicion);
    }

    // Valida las posiciones y delega el traslado al tubo origen. Devuelve true si hubo movimiento.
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

    // Devuelve true cuando todos los tubos están vacíos o completos y puros.
    public bool EstaGanado()
    {
        if (tubos.Cabecera == null)
        {
            return false; //Solo si no hay elementos.

        } else
        {
            Tube? actual;
            bool gano = true;
            for (int i = 0; i < tubos.Contador; i++)
            {
                actual = tubos.DevolverTubo(i + 1);
                if (!(actual!.EstaVacio() || actual.EstaCompleto()))
                {
                    gano = false;
                }
            }

            return gano;
        }

    }

    
    // Devuelve true si el tablero no está ganado y no existe ningún movimiento legal.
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

    
    public void ReiniciarNivel()
    {
        tubos = Niveles.CrearNivel(nivel);
    }

    // Comprueba si el origen puede trasladar capas al destino sin modificar el tablero.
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



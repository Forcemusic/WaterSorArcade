
#nullable enable

namespace WaterSortArcade.Core;

// Este nodo enlaza tubos; 
public class NodeTube
{
    public Tube Tubo { get; }

    public NodeTube? Siguiente { get; set; }

    public NodeTube(Tube tubo)
    {
        Tubo = tubo;
        Siguiente = null;
    }
}
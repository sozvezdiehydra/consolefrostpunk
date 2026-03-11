using ConsoleFrostPunkProject.Core.Enums;

namespace ConsoleFrostPunkProject.Core.Domain;

public abstract class Building
{
    public string Name { get; set; } = "Unknown building";
    public int CostWood { get; set; }
    public int CostStone { get; set; }
    public int CostGold { get; set; }
    
    public Dictionary<ResourceType, int> Costs { get; protected set; } = new();

    public abstract void Produce(City city);

    public int ConstructionTurnsRemaining { get; set; } = 3;
    public bool IsBuilt => ConstructionTurnsRemaining <= 0;
}
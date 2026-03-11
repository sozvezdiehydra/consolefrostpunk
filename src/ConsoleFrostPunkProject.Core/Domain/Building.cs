namespace ConsoleFrostPunkProject.Core.Domain;

public abstract class Building
{
    public string Name { get; set; } = "Unknown building";
    public int CostWood { get; set; }
    public int CostStone { get; set; }
    public int CostGold { get; set; }

    public abstract void Produce(City city);
}
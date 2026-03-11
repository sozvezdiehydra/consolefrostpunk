using ConsoleFrostPunkProject.Core.Enums;

namespace ConsoleFrostPunkProject.Core.Domain.Buildings;

public class Sawmill : Building
{
    public Sawmill()
    {
        Name = "Sawmill";
        Costs.Add(ResourceType.Stone, 50);
        Costs.Add(ResourceType.Wood, 30);
    }

    public override void Produce(City city)
    {
        city.Resources[ResourceType.Wood] += 15;
    }
}
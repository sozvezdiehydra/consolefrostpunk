using ConsoleFrostPunkProject.Core.Enums;

namespace ConsoleFrostPunkProject.Core.Domain.Buildings;

public class House : Building
{
    public House()
    {
        Name = "Home";
        Costs.Add(ResourceType.Wood, 30);
        Costs.Add(ResourceType.Stone, 15);
    }

    public override void Produce(City city)
    {
        city.Population += 15;
    }
}
using ConsoleFrostPunkProject.Core.Enums;

namespace ConsoleFrostPunkProject.Core.Domain.Buildings;

public class Farm : Building
{
    public Farm()
    {
        Name = "Farm";
        Costs.Add(ResourceType.Wood, 50);
        //Costs.Add();
    }

    public override void Produce(City city)
    {
        city.Resources[ResourceType.Food] += 15;
    }
}
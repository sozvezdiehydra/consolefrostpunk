namespace ConsoleFrostPunkProject.Core.Domain.Buildings;

public class Farm : Building
{
    public Farm()
    {
        Name = "Farm";
        CostWood = 20;
    }

    public override void Produce(City city)
    {
        city.Food += 10;
    }
}
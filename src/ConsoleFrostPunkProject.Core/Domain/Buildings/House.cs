namespace ConsoleFrostPunkProject.Core.Domain.Buildings;

public class House : Building
{
    public House()
    {
        Name = "Home";
        CostWood = 30;
    }

    public override void Produce(City city)
    {
        city.Population += 10;
    }
}
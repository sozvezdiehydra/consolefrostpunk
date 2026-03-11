using ConsoleFrostPunkProject.Core.Domain;
using ConsoleFrostPunkProject.Core.Domain.Buildings;

namespace ConsoleFrostPunkProject.Core.Services;

public class BuildingService
{
    public void BuildFarm(City city)
    {
        var farm = new Farm();
        city.AddBuilding(farm);
    }

    public void BuildHouse(City city)
    {
        var house = new House();
        city.AddBuilding(house);
    }

    public void BuildSawmill(City city)
    {
        var sawmill = new Sawmill();
        city.AddBuilding(sawmill);
    }
}
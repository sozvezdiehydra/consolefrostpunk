namespace ConsoleFrostPunkProject.Core.Domain;

public class City
{
    public int Population { get; set; } = 15;
    public int Food { get; set; } = 25;
    public int Wood { get; set; } = 100;
    public int Stone { get; set; }
    public int Day { get; private set; } = 1;
    
    public List<Building> Buildings { get; private set; } = new();

    public void NextDay()
    {
        Food -= Population;
        
        foreach (var building in Buildings)
        {
            building.Produce(this);
        }
        
        Day++;
    }

    public void AddBuilding(Building building)
    {
        if (Wood < building.CostWood)
        {
            throw new InvalidOperationException("Not enought wood");
        }

        Wood -= building.CostWood;
        Buildings.Add(building);
    }
}
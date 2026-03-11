using ConsoleFrostPunkProject.Core.Enums;
using System.Linq;

namespace ConsoleFrostPunkProject.Core.Domain;

public class City
{
    public int Population { get; set; } = 15;
    public int Food { get; set; } = 10;
    public int Wood { get; set; } = 100;
    public int Stone { get; set; } = 100;
    
    public int Day { get; private set; } = 1;

    public Dictionary<ResourceType, int> Resources { get; private set; } = new()
    {
        { ResourceType.Food, 20 },
        { ResourceType.Wood, 100 },
        { ResourceType.Gold, 5},
        { ResourceType.Iron, 20},
        { ResourceType.Stone, 70},
        { ResourceType.Mechanisms, 15}
    };

    public List<Building> Buildings { get; private set; } = new();
    public List<Building> ConstructionQueue { get; private set; } = new();

    public void NextDay()
    {
        Random rand = new Random();
        Resources[ResourceType.Food] -= Population * rand.Next(minValue: 1, maxValue: 3);

        for (int i = ConstructionQueue.Count - 1; i >= 0; i--)
        {
            var b = ConstructionQueue[i];
            b.ConstructionTurnsRemaining--;

            if (b.IsBuilt)
            {
                Buildings.Add(b);
                ConstructionQueue.RemoveAt(i);
            }
        }
        foreach (var building in Buildings)
        {
            building.Produce(this);
        }
        
        Day++;
    }

    public void AddBuilding(Building building)
    {
        /*if (Resources[ResourceType.Wood] < building.CostWood)
        {
            throw new InvalidOperationException("Not enought wood");
        }*/

        foreach (var cost in building.Costs)
        {
            if (Resources[cost.Key] < cost.Value)
            {
                throw new InvalidOperationException($"Not enought {cost.Key}");
            }
        }

        foreach (var cost in building.Costs)
        {
            Resources[cost.Key] -= cost.Value;
        }

        //Resources[ResourceType.Wood] -= building.CostWood;
        
        Buildings.Add(building);
    }

    public void AddQueue(Building building)
    {
        foreach (var cost in building.Costs)
        {
            Resources[cost.Key] -= cost.Value;
        }
        ConstructionQueue.Add(building);
    }

    public string GetResourcesList()
    {
        return string.Join(" | ", Resources.Select(r => $"{r.Key.ToString()}: {r.Value}"));
    }
}
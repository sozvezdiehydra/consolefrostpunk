using ConsoleFrostPunkProject.Core.Domain;
using ConsoleFrostPunkProject.Core.Services;

var myCity = new City();
var processor = new TurnProcessor();
var buildingService = new BuildingService();

while (true)
{
    Console.Clear();
    Console.WriteLine($"--- ГОРОД ---");
    Console.WriteLine($"День: {myCity.Day} | Еда: {myCity.Food} | Дерево: {myCity.Wood} | Population: {myCity.Population}");
    Console.WriteLine("--------------------------------------------");
    Console.WriteLine("1 - Следующий день");
    Console.WriteLine("2 - Построить Ферму (50 дерева)");
    Console.WriteLine("3 - Построить Дом (30 дерева)");
    Console.WriteLine("q - Выход");
    Console.Write("Ваш выбор: ");
    
    var key = Console.ReadKey(true).Key; 

    if (key == ConsoleKey.Q) 
    {
        break; 
    }
    else if (key == ConsoleKey.D1)
    {
        processor.ProcessTurn(myCity);
    }
    else if (key == ConsoleKey.D2) 
    {
        try 
        {
            buildingService.BuildFarm(myCity);
            Console.WriteLine("\nФерма успешно построена!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка: {ex.Message}");
        }
        Console.WriteLine("Нажмите любую клавишу...");
        Console.ReadKey();
    }
    else if (key == ConsoleKey.D3)
    {
        try
        {
            buildingService.BuildHouse(myCity);
            Console.WriteLine("\n House");

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
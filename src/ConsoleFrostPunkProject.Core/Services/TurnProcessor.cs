namespace ConsoleFrostPunkProject.Core.Services;

public class TurnProcessor
{
    public void ProcessTurn(Domain.City city)
    {
        city.NextDay();
    }
}
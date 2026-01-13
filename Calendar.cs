namespace knightmoves;
public class Calendar
{
    public string[] Seasons = {"Summer", "Fall", "Winter", "Spring"};

    public void FindCurrentSeason(){
        var month = DateTime.Now.Month;
        string currentSeason;

        if (month >= 3 && month <= 5)
        {
            currentSeason = Seasons[3]; // Spring
        }
        else if (month >= 6 && month <= 8)
        {
            currentSeason = Seasons[0]; // Summer
        }
        else if (month >= 9 && month <= 11)
        {
            currentSeason = Seasons[1]; // Fall
        }
        else
        {
            currentSeason = Seasons[2]; // Winter
        }

        Console.WriteLine($"The current season is: {currentSeason}");
    }
}

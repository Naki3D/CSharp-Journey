Random random = new Random();

Console.WriteLine("Would you like to play? (Y/N)");
if (ShouldPlay()) 
{
    PlayGame();
}

void PlayGame() 
{
    var play = true;

    while (play) 
    {
        var target= SetTarget();
        Console.WriteLine($"Roll a number greater than {target} to win!");

        var roll = GetRollValue();
        Console.WriteLine($"You rolled a {roll}");

        Console.WriteLine(WinOrLose(target,roll));
        Console.WriteLine("\nPlay again? (Y/N)");
        play = ShouldPlay();
    }
}

bool ShouldPlay()
{    
    if (Console.ReadLine() != "Y")
    {
        return false;
    }
    return true;
}

int SetTarget()
{
    var rand = new Random();
    return rand.Next(1,5);
}

int GetRollValue()
{
    var rand = new Random();
    return rand.Next(1,6);
}

string WinOrLose(int target, int roll)
{
    string result = "You lose!";
    result = target < roll ? "You Win!": result ;
    return result;
}
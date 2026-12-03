int chocoLevel = 8;
bool winCondition = chocoLevel == 0;
while (chocoLevel > 0)
{
    Console.WriteLine("Take a bite of chocolate! (Press '1' for a small bite, '2' for a large bite, and '3' for an ambitious bite)");
    int smallBite = 2;
    int largeBite = 4;
    int ambitiousBite = 6;

    int playerCheckInput = int.Parse(Console.ReadLine());
    if (playerCheckInput == 1)
    {
        Console.WriteLine("Took a small bite!");
        chocoLevel -= smallBite;
    }
    else if (playerCheckInput == 2)
    {
        Console.WriteLine("Took a big bite!");
        chocoLevel -= largeBite;
    }
    else
    {
        Console.WriteLine("Took an ambitious bite!");
        chocoLevel -= ambitiousBite;
    }
    Console.WriteLine("Pieces of chocolate left: " + chocoLevel);
    Console.WriteLine("/////////////////////////////////////");
    if (chocoLevel == 0)
    {
        Console.WriteLine("You finished a candy bar!");
    }
    if (chocoLevel < 0)
    {
        Console.WriteLine("You were too greedy and ate the wrapper. You choked and died.");
    }
}
int chocoLevel = 8;
int starterLevel = 0;
bool winCondition = chocoLevel == 0;
while (chocoLevel > 0)
{
    Console.WriteLine("Take a bite of chocolate! (Press '1' for a small bite, '2' for a large bite, and '3' for an ambitious bite)");
    Console.ResetColor();
    Console.WriteLine(@"        ________");
    Console.WriteLine(@"      /          \ ");
    Console.WriteLine(@"     |  \_______/ |");
    Console.WriteLine(@"     |   ______   |");
    Console.WriteLine(@"     |  /      \  |     ___    ");
    Console.WriteLine(@"      \ \______/ /     |   |   ");
    Console.WriteLine(@"       \________/    -_|_-_|_    ");
    Console.WriteLine(@"            |__________|   | -    ");
    Console.WriteLine(@"           /|          |___|     ");
    Console.WriteLine(@"          / |");
    Console.WriteLine(@"         /  |");
    Console.WriteLine(@"        /   |");
    Console.WriteLine(@"            |");
    Console.WriteLine(@"            |");
    Console.WriteLine(@"           / \");
    Console.WriteLine(@"          /   \");
    Console.WriteLine(@"         /     \");
    int smallBite = 2;
    int largeBite = 4;
    int ambitiousBite = 6;

    int playerCheckInput = int.Parse(Console.ReadLine());
    if (playerCheckInput == 1)
    {
        Console.WriteLine("Took a small bite!");
        chocoLevel -= smallBite;
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(@"  __________ ");
        Console.WriteLine(@" /          \");
        Console.WriteLine(@"| \________/ |");
        Console.WriteLine(@"|     ____   |");
        Console.WriteLine(@"|     \   \  |");
        Console.WriteLine(@" \_____^+^^+/");
        Console.WriteLine(@"      ||\___\");
        Console.WriteLine(@"     //\\");
        Console.WriteLine(@"    //||\\");
        Console.WriteLine(@"   // || \\");
        Console.WriteLine(@"  //  ||  \\");
        Console.WriteLine(@"      ||");
        Console.WriteLine(@"      ||");
        Console.WriteLine(@"     //\\");
        Console.WriteLine(@"    //  \\");
        Console.WriteLine(@"   //    \\");
        Console.WriteLine(@"  //      \\");
    }
    else if (playerCheckInput == 2)
    {
        Console.WriteLine("Took a big bite!");
        chocoLevel -= largeBite;
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(@"  __________ ");
        Console.WriteLine(@" /          \");
        Console.WriteLine(@"| \________/ |");
        Console.WriteLine(@"|     ____   |");
        Console.WriteLine(@"|     \   \  |");
        Console.WriteLine(@" \_____^+^^+/");
        Console.WriteLine(@"      ||\___\");
        Console.WriteLine(@"     //\\");
        Console.WriteLine(@"    //||\\");
        Console.WriteLine(@"   // || \\");
        Console.WriteLine(@"  //  ||  \\");
        Console.WriteLine(@"      ||");
        Console.WriteLine(@"      ||");
        Console.WriteLine(@"     //\\");
        Console.WriteLine(@"    //  \\");
        Console.WriteLine(@"   //    \\");
        Console.WriteLine(@"  //      \\");
    }
    else
    {
        Console.WriteLine("Took an ambitious bite!");
        chocoLevel -= ambitiousBite;
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(@"  __________ ");
        Console.WriteLine(@" /          \");
        Console.WriteLine(@"| \________/ |");
        Console.WriteLine(@"|     ____   |");
        Console.WriteLine(@"|     \   \  |");
        Console.WriteLine(@" \_____^+^^+/");
        Console.WriteLine(@"      ||\___\");
        Console.WriteLine(@"     //\\");
        Console.WriteLine(@"    //||\\");
        Console.WriteLine(@"   // || \\");
        Console.WriteLine(@"  //  ||  \\");
        Console.WriteLine(@"      ||");
        Console.WriteLine(@"      ||");
        Console.WriteLine(@"     //\\");
        Console.WriteLine(@"    //  \\");
        Console.WriteLine(@"   //    \\");
        Console.WriteLine(@"  //      \\");
        Random chokingChance = new Random();
        int rand = chokingChance.Next(1, 6);

        if (rand >= 5)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(@"                         __________________                 ");
            Console.WriteLine(@"                        /   ____________   \                ");
            Console.WriteLine(@"                       /                    \               ");
            Console.WriteLine(@"                       |   (O)        (O)    |              ");
            Console.WriteLine(@"                       |        _____        |              ");
            Console.WriteLine(@"                       |       /     \       |              ");
            Console.WriteLine(@"                       |       |     |       |              ");
            Console.WriteLine(@"                       \       \ ___ /       /              ");
            Console.WriteLine(@"                        \___________________/               ");
            Console.WriteLine(@"                       _______|     |_______                ");
            Console.WriteLine(@"                      /  _____))   ((_____  \               ");
            Console.WriteLine(@"                     /  /  ___|-----|____ \  \              ");
            Console.WriteLine(@"                     |__| |++++++++++++++| |__|             ");
            Console.WriteLine(@"                     \ + \|++++I LOVE++++|/ + /              ");
            Console.WriteLine(@"                       \__|++++CHOCO!++++|__/               ");
            Console.WriteLine(@"                          |++++++++++++++|                  ");
            Console.WriteLine(@"                          |______________|                  ");
            Console.WriteLine(@"                          \______________/                  ");
            Console.WriteLine(@"                             |  |  |  |                     ");
            Console.WriteLine(@"                             |  |  |  |                     ");
            Console.WriteLine(@"                             |  |  |  |                     ");
            Console.WriteLine(@"                             |__|  |__|                     ");
            Console.WriteLine("You were too ambitious and choked on your bite.");
            Console.WriteLine("Game over.");
            break;
        }
    }
    Console.WriteLine("Pieces of chocolate left: " + chocoLevel);
    Console.WriteLine("/////////////////////////////////////");
    if (chocoLevel == 0)
    {
        Console.WriteLine("You finished a candy bar!");
        starterLevel += 1;
        Console.WriteLine("Bars Eaten: " + starterLevel);
        Console.WriteLine("Continue on? (Press '1' for yes, '2' for no.)");
        int playerContinue = int.Parse(Console.ReadLine());
        if (playerContinue == 1)
        {
            chocoLevel = 8;
        }
        if (playerContinue == 2)
        {
            break;
        }
    }
    if (chocoLevel < 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(@"                         __________________                 ");
        Console.WriteLine(@"                        /   ____________   \                ");
        Console.WriteLine(@"                       /                    \               ");
        Console.WriteLine(@"                       |   (O)        (O)    |              ");
        Console.WriteLine(@"                       |        _____        |              ");
        Console.WriteLine(@"                       |       /     \       |              ");
        Console.WriteLine(@"                       |       |     |       |              ");
        Console.WriteLine(@"                       \       \ ___ /       /              ");
        Console.WriteLine(@"                        \___________________/               ");
        Console.WriteLine(@"                       _______|     |_______                ");
        Console.WriteLine(@"                      /  _____))   ((_____  \               ");
        Console.WriteLine(@"                     /  /  ___|-----|____ \  \              ");
        Console.WriteLine(@"                     |__| |++++++++++++++| |__|             ");
        Console.WriteLine(@"                     \ + \|++++I LOVE++++|/ + /              ");
        Console.WriteLine(@"                       \__|++++CHOCO!++++|__/               ");
        Console.WriteLine(@"                          |++++++++++++++|                  ");
        Console.WriteLine(@"                          |______________|                  ");
        Console.WriteLine(@"                          \______________/                  ");
        Console.WriteLine(@"                             |  |  |  |                     ");
        Console.WriteLine(@"                             |  |  |  |                     ");
        Console.WriteLine(@"                             |  |  |  |                     ");
        Console.WriteLine(@"                             |__|  |__|                     ");
        Console.WriteLine("You were too greedy and ate the wrapper. You choked and died.");
    }
    Random allergyChance = new Random();
    int allergyRand = allergyChance.Next(1, 31);

    if (allergyRand >= 30)
    {
        Console.WriteLine(@"              ___________________");
        Console.WriteLine(@"             /   ____________    \");
        Console.WriteLine(@"            /                     \");
        Console.WriteLine(@"            |   (O)        (O)    |");
        Console.WriteLine(@"            |        _____        |");
        Console.WriteLine(@"            |       /     \       |");
        Console.WriteLine(@"            |       |     |       |");
        Console.WriteLine(@"            \       \ ___ /       /");
        Console.WriteLine(@"             \___________________/");
        Console.WriteLine(@"             _______|     |_______");
        Console.WriteLine(@"            /  _____))   ((_____  \");
        Console.WriteLine(@"           /  /  ___|-----|____ \  \");
        Console.WriteLine(@"           |__| |              | |__|");
        Console.WriteLine(@"            \  \|   I LOVE     |/  /");
        Console.WriteLine(@"             \__|   CHOCO!     |__/");
        Console.WriteLine(@"                |              |");
        Console.WriteLine(@"                |______________|");
        Console.WriteLine(@"                \______________/");
        Console.WriteLine(@"                   |  |  |  |");
        Console.WriteLine(@"                   |  |  |  |");
        Console.WriteLine(@"                   |  |  |  |");
        Console.WriteLine(@"                   |__|  |__|");
        Console.WriteLine("You were allergic to chocolate and died of anaphylactic shock.");
        Console.WriteLine("Game over.");
        break;
    }
}

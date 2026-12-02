// Console.WriteLine(@"  __________ ");
// Console.WriteLine(@" /          \");
// Console.WriteLine(@"| \________/ |");
// Console.WriteLine(@"|     ____   |");
// Console.WriteLine(@"|     \   \  |");
// Console.WriteLine(@" \_____^+^^+/");
// Console.WriteLine(@"      ||\___\");
// Console.WriteLine(@"     //\\");
// Console.WriteLine(@"    //||\\");
// Console.WriteLine(@"   // || \\");
// Console.WriteLine(@"  //  ||  \\");
// Console.WriteLine(@"      ||");
// Console.WriteLine(@"      ||");
// Console.WriteLine(@"     //\\");
// Console.WriteLine(@"    //  \\");
// Console.WriteLine(@"   //    \\");
// Console.WriteLine(@"  //      \\");

// Console.WriteLine(@"                         __________________                 ");
// Console.WriteLine(@"                        /   ____________   \                ");
// Console.WriteLine(@"                       /                    \               ");
// Console.WriteLine(@"                       |   (O)        (O)    |              ");
// Console.WriteLine(@"                       |        _____        |              ");
// Console.WriteLine(@"                       |       /     \       |              ");
// Console.WriteLine(@"                       |       |     |       |              ");
// Console.WriteLine(@"                       \       \ ___ /       /              ");
// Console.WriteLine(@"                        \___________________/               ");
// Console.WriteLine(@"                       _______|     |_______                ");
// Console.WriteLine(@"                      /  _____))   ((_____  \               ");
// Console.WriteLine(@"                     /  /  ___|-----|____ \  \              ");
// Console.WriteLine(@"                     |__| |              | |__|             ");
// Console.WriteLine(@"                      \  \|   I LOVE     |/  /              ");
// Console.WriteLine(@"                       \__|   CHOCO!     |__/               ");
// Console.WriteLine(@"                          |              |                  ");
// Console.WriteLine(@"                          |______________|                  ");
// Console.WriteLine(@"                          \______________/                  ");
// Console.WriteLine(@"                             |  |  |  |                     ");
// Console.WriteLine(@"                             |  |  |  |                     ");
// Console.WriteLine(@"                             |  |  |  |                     ");
// Console.WriteLine(@"                             |__|  |__|                     ");
// Console.WriteLine(@"                                                            ");
// Console.WriteLine(@"                                                            ");
// Console.WriteLine(@"                                                            ");

// Console.WriteLine(@"        ________");
// Console.WriteLine(@"      /          \ ");
// Console.WriteLine(@"     |  \_______/ |");
// Console.WriteLine(@"     |   ______   |");
// Console.WriteLine(@"     |  /      \  |     ___    ");
// Console.WriteLine(@"      \ \______/ /     |   |   ");
// Console.WriteLine(@"       \________/    -_|_-_|_    ");
// Console.WriteLine(@"            |__________|   | -    ");
// Console.WriteLine(@"           /|          |___|     ");
// Console.WriteLine(@"          / |");
// Console.WriteLine(@"         /  |");
// Console.WriteLine(@"        /   |");
// Console.WriteLine(@"            |");
// Console.WriteLine(@"            |");
// Console.WriteLine(@"           / \");
// Console.WriteLine(@"          /   \");
// Console.WriteLine(@"         /     \");

// Console.WriteLine(@"    _");
// Console.WriteLine(@"   / |");
// Console.WriteLine(@"  |  |");
// Console.WriteLine(@"  |  |");
// Console.WriteLine(@"   \_|");


Random chokingChance = new Random();
int rand = chokingChance.Next(1, 6);

if (rand >= 5)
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
    Console.WriteLine("You were too ambitious and choked on your bite.");
    Console.WriteLine("Game over.");
}

Random allergyChance = new Random();
int allergyRand = allergyChance.Next(1, 16);

if (allergyRand >= 15)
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
}
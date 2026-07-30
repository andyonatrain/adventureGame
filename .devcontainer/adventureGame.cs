
Console.WriteLine("Welcome to the Adventure Game!");
Console.WriteLine("Enter your character's name: ");
string playerName = Console.ReadLine();
Console.WriteLine("Choose your character type (Warrior, Wizard or Archer)");
string characterType = Console.ReadLine();

if (characterType.ToLower() == "warrior")
{
    Console.WriteLine("You have chosen the path of the Warrior, strong and brave. You pick up your trusty sword.");
}
else if (characterType.ToLower() == "wizard")
{
    Console.WriteLine("You have chosen the path of the Wizard, wise and powerful. You pick up your ancient staff.");
}
else if (characterType.ToLower() == "archer")
{
    Console.WriteLine("You have chosen the path of the Archer, agile and precise. You pick up your bow and quiver of arrows.");
}
else
{
    Console.WriteLine("Invalid character type. Defaulting to Warrior.");
    characterType = "warrior";
}

Console.WriteLine($"You, {playerName} the {characterType} find yourself at the edge of a dark forest.");
Console.WriteLine("Do you enter the forest or camp outside? (Enter/Camp)");

string choice1 = Console.ReadLine();

if(choice1.ToLower() == "enter")
{
    Console.WriteLine("You bravely enter the forest");
}
else
{
    Console.WriteLine("You decide to camp out and wait for daylight.");
}

bool gameContinues = true;

while (gameContinues)
{
    Console.WriteLine("You come to a fork in the road. Go left or right?");
    string direction = Console.ReadLine();
    if (direction.ToLower() == "left")
    {
        Console.WriteLine("You find a treasure chest!");
        gameContinues = false;
    }
    else
    {
        Console.WriteLine("You encounter a wild beast!");
        Console.WriteLine("Do you fight or flee? (fight/flee)");
        string fightChoice = Console.ReadLine();
        if (fightChoice.ToLower() == "fight")
        {
            Random random = new Random();
            int luck = random.Next(1, 11);
            if(characterType.ToLower() == "warrior")
            {
                luck += 2;
            }
            else if(characterType.ToLower() == "wizard")
            {
                luck += 1;
            }
            else
            {
                luck += 0;
            }

            if (luck > 5)
            {
                Console.WriteLine("You beat the wild beast!");
                if (luck > 8)
                {
                    Console.WriteLine("The wild beast drops a treasure!");
                }
            }
            else
            {
                Console.WriteLine("The beast attacks you where you don't expect it!");
                Console.WriteLine("It rams its tusks into your chest and you bleed out.");
                gameContinues = false;
            }
        }
    }
}

Console.WriteLine("Game Over " + playerName + "!");
Console.WriteLine("Thank you for playing the game!");

Console.ReadKey();
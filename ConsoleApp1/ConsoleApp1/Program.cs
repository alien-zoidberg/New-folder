Console.WriteLine("You find you're self in a pale white room.");
Console.WriteLine("The last thing you can remember is being hit by a car while crossing a road.");
Console.WriteLine("So how did you end up here?");
Console.WriteLine("Well, it doesn't matter. You're here now.");
Console.WriteLine("The best thing to do is to figure out what's going on.");
Console.ReadLine();

Console.WriteLine("");
Console.WriteLine("You take a look around.");
Console.WriteLine("Other than your self, the only thing ocupying the room is a pedestal in the rooms center.");
Console.WriteLine("Feeling rather curious, you aproche it.");
Console.ReadLine();

Console.WriteLine("");
Console.WriteLine("Atop the pedestal you find two buttons, one  red, one blue.");
Console.WriteLine("At further inspection there apears to be a set of instructions next to said buttons");
Console.WriteLine("It reads:");
Console.ReadLine();

Console.WriteLine("");
Console.WriteLine("Unfortunately for you, you died in a trafic accident");
Console.WriteLine("But fear not!");
Console.WriteLine("You may now chose if you will be reincarnated or sent to the afterlife.");
Console.WriteLine("If you want to be reincarnated press the red button.");
Console.WriteLine("If you want to be sent to the afterlife press the blue button.");
Console.ReadLine();

Console.WriteLine("");
Console.WriteLine("Seeing as you have no other choice you will have to press one of the buttons.");
ChooseButton:
// The previous line is a lable.
Console.WriteLine("Which do you choose?");
Console.WriteLine("Answer with: [red] or [blue]");

// bool t = 4 != 4 || 3 < 6; 
//bool true/false check 
// != switches a true/false 
// && as well as 
// || either or

string choice = Console.ReadLine();
choice = choice.ToLower();

// .ToLower converts all writen responses to lower case letters.

if (choice == "red")
{
    Console.WriteLine("You press the red button.");
    Console.WriteLine("A screen apears before you. It reads:");
    Console.WriteLine("You have decided to be reincarnated.");
    ChooseReincarnation:
    Console.WriteLine("Would you like to be reborn in this world or another one?");
    Console.WriteLine("Answer with: [this world] or [another world].");

    string chosenWorld = Console.ReadLine();
    chosenWorld = chosenWorld.ToLower();

    if (chosenWorld == "this wold")
    {
        Console.WriteLine("You hear a voice wring out in your ears");
        Console.WriteLine("You have chosen to be reborn on earth.");
        Console.WriteLine("Go and live this new life to the fullest!");
    }
    else if (chosenWorld == "another world")
    {
        Console.WriteLine("You hear a voice wring out in your ears.");
        Console.WriteLine("You have chosen to be reborn in an unknown world.");
        Console.WriteLine("Best of luck staying alive!");
    }
    else
    {
        Console.WriteLine("You must choose a world to be reborn in.");
        Console.WriteLine("You have no other choice.");
        goto ChooseReincarnation;
        // goto makes the program run from the following lable.
    }
}
else if (choice == "blue")
{
    Console.WriteLine("You press the blue button.");
    Console.WriteLine("A screen apears before you. It reads:");
    Console.WriteLine("You have chosen to go directly to the afterlife.");
    Console.WriteLine("This is considerd forfiting your own life, which is a sin.");
    Console.WriteLine("Therefore you shall be sent to hell.");
    Console.WriteLine("You really should have chosen better.");
    Console.ReadLine();

    Console.WriteLine("Just as you finish reading the message the floor beneeth your feet crumbles.");
    Console.WriteLine("You fall into eternal darkness");
}
else
{
    Console.WriteLine("The only thing you can do at this moment is press one of the buttons.");
    goto ChooseButton;
}

// fore an "if" or "else" statment to work everything has to be in between {}

Console.ReadLine();
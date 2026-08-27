using System.Security.Principal;

Console.WriteLine("What's your name?");

string name = Console.ReadLine();
Console.WriteLine($"Hello {name}, it's nice to meet you!");

Console.WriteLine($"What is your hobby?");
string hobby = Console.ReadLine();
Console.WriteLine($"{hobby}, good to know. I mostly read manga.");

Console.WriteLine($"Do you have a favorite food?");
string food = Console.ReadLine();
Console.WriteLine($"{food}, I see. It sounds nice.");

Console.ReadKey();

Console.WriteLine("...");

Console.ReadKey();

Console.WriteLine($"Well, I don't have anything else to ask so...");

Console.ReadKey();

Console.WriteLine($"Bye!");

Console.ReadLine();
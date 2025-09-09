using LearnCSharp10.Task1;

Task1 printer = new Task1();

string? chooseSection;

do
{
    Console.WriteLine("Choose what dou you want to do?");
    Console.WriteLine("Section 1 press 1");
    Console.WriteLine("Section 2 press 2");
    Console.WriteLine("Press 3 to exit");
    chooseSection = Console.ReadLine();

    if (chooseSection == "1")
    {
        Console.WriteLine("Print your message");
        printer.PrintMessage();
    }

    if (chooseSection == "2")
    {
        Console.WriteLine("Print your message");
        printer.PrintMessage();
    }

} while (chooseSection != "3");
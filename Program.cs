using DsaCode.Runner;

namespace DsaCode;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Select Topic: ");
        Console.WriteLine(" 1. Linked List 2. Tree");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1: new LinkedListRunner().Run();
                break;
            case 2: new TreeRunner().Run();
                break;

            default: Console.WriteLine("Invalid Choice");
                break;
        }
    }
}

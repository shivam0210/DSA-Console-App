using DsaCode.Runner;

namespace DsaCode;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Select Topic: ");
        Console.WriteLine(" 1. LinkedList 2. Stack 3. Queue 4. Tree 5. Graph");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1: new LinkedListRunner().Run();
                break;
            case 2: new StackRunner().Run();
                break;
            case 3: new QueueRunner().Run();
                break;
            case 4: new TreeRunner().Run();
                break;
            case 5: new GraphRunner().Run();
                break;

            default: Console.WriteLine("Invalid Choice");
                break;
        }
    }
}

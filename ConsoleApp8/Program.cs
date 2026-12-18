int num1 = Convert.ToInt32(Console.ReadLine());
int num2 = Convert.ToInt32(Console.ReadLine());
string operation = Console.ReadLine();
switch (operation)
{
    case("+"):
        Console.WriteLine(num1 + num2);
        break;
    case ("-"):
        Console.WriteLine(num1 - num2);
        break;
    case ("*"):
        Console.WriteLine(num1 * num2);
        break;
    case ("/"):
        if (num2 == 0)
        {
            Console.WriteLine("Divide by zero");
        }
        else
        {
            Console.WriteLine(num1 / num2);
        }
        
        break;
    
    
}
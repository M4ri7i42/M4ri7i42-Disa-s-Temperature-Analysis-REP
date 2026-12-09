
using Disa_s_Temperature_Analysis;




Analyzer analyzerTool = new Analyzer();

//analyzerTool.DisplayList();

//analyzerTool.ReverseDisplayList();

analyzerTool.MiddleTemperature();

Console.ReadLine();







bool playing = true;

while (playing)
{
    Console.WriteLine("Welcome to the analyzer!");
    Console.WriteLine("To use the analyzer tool press corresponding option number:");
    Console.WriteLine("(Option 1) [1]");
    Console.WriteLine("(Option 2) [2]");
    Console.WriteLine("(Option 3) [3]");
    Console.WriteLine("(Option 4) [4]");
    Console.WriteLine("(Option 5) [5]");
    Console.WriteLine("(Option 6) [6]");
    Console.WriteLine("(Option 7) [7]");
    Console.WriteLine("(Option 8) [8]");
    Console.WriteLine("(Option 9) [9]");
    Console.WriteLine("(Exit application) [10]");
    
    Console.WriteLine(); // Creates an empty row

    Console.Write("Type here: ");
    
    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            //Anropa metod 1 här osv...
            break;
        
        case "2":
            break;
        
        case "3":
            break;

        case "4":
            break;
        
        case "5":
            break;
        
        case "6":
            break;
        
        case "7":
            break;

        case "8":
            break;
        
        case "9":
            break;
                
        case "10":
            Console.Clear();
            playing = false;
            Console.WriteLine("Session Terminated");
            Environment.Exit(0);
            break;
        
        default:
            Console.Clear();
            Console.WriteLine("Invalid menu option, try again!");
            break;
    }
}
    








    









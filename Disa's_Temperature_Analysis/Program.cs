
using Disa_s_Temperature_Analysis;




Analyzer analyzerTool = new Analyzer();

Console.WriteLine(analyzerTool);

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

                case null:
                case "10":
                    playing = false;
                    break;

                default:
                    Console.WriteLine("Invalid menu option, try again!");
                    break;
            }

            /*string menuOptions_Input = Console.ReadLine();

    while (menuOptions_Input != "1" && menuOptions_Input != "2" && menuOptions_Input != "3" && menuOptions_Input != "4" && menuOptions_Input != "5" && menuOptions_Input != "6" && menuOptions_Input != "7" && menuOptions_Input != "8" && menuOptions_Input != "9" && menuOptions_Input != "10")
    {
        Console.WriteLine("[ERROR] Input is not between 1-10");
        Console.WriteLine("To use the analyzer tool press [1] or [2]");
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
        menuOptions_Input += Console.ReadLine();



        switch (menuOptions_Input)
        {
            case "1":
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
                break;


        }
    }*/
}
    








    









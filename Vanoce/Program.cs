namespace Vanoce;

class Program
{
    static List<string> darky = new List<string>();
    static void NacteniDarku()
    {
        string input = "";
        Console.WriteLine("Co nadeli jezisek?");
        do
        { 
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                darky.Add(input);
            }
           
            
        } while (!string.IsNullOrWhiteSpace(input));
    }

    static void VypsaniDarku()
    {
        int pocet = 0;
        foreach (string darek in darky)
        {
            Console.WriteLine(darek);
            pocet++;
        }

        Console.WriteLine("Pocet darku: "+pocet);
            
    }
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        
        NacteniDarku();
        VypsaniDarku();
    }
}
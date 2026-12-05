internal class Program
{
    private static void Main(string[] args)
    {
        // uitlezen van data uit de console
        Console.WriteLine("Wat is is uw voornaam:");
        string voornaam = Console.ReadLine();
        Console.WriteLine("Wat is uw naam: ");
        string lastname = Console.ReadLine();
        Console.WriteLine("Wat is uw leeftijd");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Mijn naam is '{voornaam} {lastname}' en ik ben {age} jaar oud.");

    }
}
namespace _1.For_loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                // Vraag een karakter
                Console.WriteLine("Geef een karakter:");
                char karakter = Convert.ToChar(Console.ReadLine());

                // Vraag een cijfer
                Console.WriteLine("Geef een cijfer:");
                int cijfer = Convert.ToInt32(Console.ReadLine());

                // Resultaat
                Console.WriteLine("---");
                for (int i = 0; i < cijfer; i++)
                {
                    Console.WriteLine(karakter);
                }
                Console.WriteLine("---");
            }
        }



    }
}


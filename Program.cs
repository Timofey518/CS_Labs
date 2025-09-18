using CyberSport;

class Program
{
    private static void Main(string[] args)
    {
        string cyberSportsmans = "cyber.txt";
        string outCyber = "outCyber.txt";

        if(!File.Exists(cyberSportsmans))
        {
            Console.WriteLine($"Файл {cyberSportsmans} не существует");
        }

        List<CyberMan> cyberMan = new List<CyberMan>();
        using var reader = new StreamReader(cyberSportsmans);
        string line = reader.ReadLine();
        reader.ReadLine(); // пропускаем 1 строкy
        while (line != null)
        {
            string[] el = line.Split(' ');



        }
     }
}

using System.Security.Cryptography.X509Certificates;

namespace Athletes
{
public class Program
    {
    public static void Main(string[] args)
        {
        AthleteManager manager = new AthleteManager();

            manager.AddAthlete(new Athlete(1, "Baranauskas", "Lithuania", "Male", 101.5, 31));
            manager.AddAthlete(new Athlete(2, "Berzins", "Latvia", "Male", 99.8, 25));
            manager.AddAthlete(new Athlete(3, "Gidgiriunas", "Lithuania", "Male", 97.4, 27));
            manager.AddAthlete(new Athlete(4, "Milov", "Estonia", "Male", 75.6, 24));
            manager.AddAthlete(new Athlete(5, "Onoo", "Finland", "Male", 89.9, 41));
            manager.AddAthlete(new Athlete(6, "Mueller", "Germany", "Male", 68.7, 19));
            manager.AddAthlete(new Athlete(7, "Paisaena", "Italy", "Male", 50.1, 18));

            manager.PrintAthletes();

            Console.Write("Enter the number of the Athlete you wish to delete: ");
            int choice = int.Parse(Console.ReadLine());

            manager.RemoveDesiredAthlete(choice - 1);


            Console.Write("Enter name of desired athletes name or nationality\n");
            String searchText = (Console.ReadLine());


            List<Athlete> foundAthletes = manager.FindAthlete(searchText);

            if (foundAthletes.Count == 0)
            {
                Console.WriteLine("No athlete found.\n");
            }
            else
            {
                Console.WriteLine("Athlete(s) found:\n ");

                foreach (Athlete athlete in foundAthletes)
                {
                    Console.WriteLine(athlete);
                }
            }

            double maleAverage = manager.CalcWeights("Male");
            double femaleAverage = manager.CalcWeights("Female");

            Console.WriteLine($"Average male weight: {maleAverage:F2} kg");
            Console.WriteLine($"Average female weight: {femaleAverage:F2} kg");

            manager.NameSort();

            Console.WriteLine("Athletes sorted by surname:\n\n");
            manager.PrintAthletes();

        }
    }
}
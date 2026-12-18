namespace Lab_06_firstLevel;

public class Task4
{
    struct Athlete
    {
        public string Name;
        public int BestJump;

        public Athlete(string name, int firstJump, int secondJump)
        {
            Name = name;
            BestJump = Math.Max(firstJump, secondJump);
        }
    }

    public static void Run()
    {
        Athlete[] athletes =
        {
            new Athlete("Иванов", 175, 180),
            new Athlete("Петров", 190, 185),
            new Athlete("Сидоров", 170, 175),
            new Athlete("Смирнов", 180, 185)
        };

        // Ставим спортсменов с лучшим результатом выше.
        for (int i = 0; i < athletes.Length - 1; i++)
        {
            for (int j = 0; j < athletes.Length - 1 - i; j++)
            {
                if (athletes[j].BestJump < athletes[j + 1].BestJump)
                {
                    Athlete temp = athletes[j];
                    athletes[j] = athletes[j + 1];
                    athletes[j + 1] = temp;
                }
            }
        }

        for (int i = 1; i < athletes.Length + 1; i++)
        {
            Console.WriteLine($"{i}. {athletes[i - 1].Name} — {athletes[i - 1].BestJump} см");
        }
    }
}
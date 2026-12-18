public class Task3
{
    struct Athlete
    {
        public string Name;
        public int[] Jumps;

        public Athlete(string name, int[] jumps)
        {
            Name = name;
            Jumps = jumps;
        }

        public int BestJump()
        {
            int best = Jumps[0];

            for (int i = 1; i < Jumps.Length; i++)
            {
                if (Jumps[i] > best)
                {
                    best = Jumps[i];
                }
            }

            return best;
        }
    }

    public static void Run()
    {
        // Результаты трёх попыток в сантиметрах.
        Athlete[] athletes =
        {
            new Athlete("Иванов", new int[] { 510, 525, 515 }),
            new Athlete("Петров", new int[] { 550, 540, 535 }),
            new Athlete("Сидоров", new int[] { 495, 505, 500 }),
            new Athlete("Смирнов", new int[] { 520, 530, 540 })
        };

        // Ставим спортсменов с лучшим прыжком выше.
        for (int i = 0; i < athletes.Length - 1; i++)
        {
            for (int j = 0; j < athletes.Length - 1 - i; j++)
            {
                if (athletes[j].BestJump() < athletes[j + 1].BestJump())
                {
                    Athlete temp = athletes[j];
                    athletes[j] = athletes[j + 1];
                    athletes[j + 1] = temp;
                }
            }
        }

        Console.WriteLine($"{"Место", -6} {"Фамилия", -15} {"Лучший прыжок, см", 18}");

        for (int i = 0; i < athletes.Length; i++)
        {
            Console.WriteLine($"{i + 1, -6} {athletes[i].Name, -15} {athletes[i].BestJump(), 18}");
        }
    }
}
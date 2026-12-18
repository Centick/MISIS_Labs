public class Task3
{
    struct Team
    {
        public string Name;
        public int[] Places;

        public Team(string name, int[] places)
        {
            Name = name;
            Places = places;
        }

        public int GetPoints()
        {
            int points = 0;

            for (int i = 0; i < Places.Length; i++)
            {
                if (Places[i] <= 5)
                {
                    points += 6 - Places[i];
                }
            }

            return points;
        }

        public bool HasFirstPlace()
        {
            for (int i = 0; i < Places.Length; i++)
            {
                if (Places[i] == 1)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public static void Run()
    {
        Team[] teams =
        {
            new Team("Тима1", new int[] { 2, 4, 7, 10, 13, 16 }),
            new Team("Тима2", new int[] { 1, 5, 8, 11, 14, 17 }),
            new Team("Тима3", new int[] { 3, 6, 9, 12, 15, 18 })
        };

        Team winner = teams[0];
        int maxPoints = winner.GetPoints();

        for (int i = 0; i < teams.Length; i++)
        {
            int points = teams[i].GetPoints();
            Console.WriteLine($"{teams[i].Name} - {points} баллов");

            // При равенстве баллов проверяем, есть ли в команде участник с 1-м местом.
            if (points > maxPoints || (points == maxPoints && teams[i].HasFirstPlace()))
            {
                winner = teams[i];
                maxPoints = points;
            }
        }

        Console.WriteLine($"Победитель: {winner.Name}");
    }
}
public class Task4
{
    struct Skier
    {
        public string Name;
        public int Group;
        public int Time;

        public Skier(string name, int group, int time)
        {
            Name = name;
            Group = group;
            Time = time;
        }
    }

    static void SortByTime(Skier[] group)
    {
        for (int i = 0; i < group.Length - 1; i++)
        {
            for (int j = 0; j < group.Length - 1 - i; j++)
            {
                if (group[j].Time > group[j + 1].Time)
                {
                    Skier temp = group[j];
                    group[j] = group[j + 1];
                    group[j + 1] = temp;
                }
            }
        }
    }

    public static void Run()
    {
        // Время указано в секундах.
        Skier[] firstGroup =
        {
            new Skier("Иванов", 1, 325),
            new Skier("Петров", 1, 302),
            new Skier("Сидоров", 1, 318)
        };

        Skier[] secondGroup =
        {
            new Skier("Смирнов", 2, 310),
            new Skier("Волков", 2, 335),
            new Skier("Орлов", 2, 297)
        };

        SortByTime(firstGroup);
        SortByTime(secondGroup);

        Skier[] results = new Skier[firstGroup.Length + secondGroup.Length];
        int firstIndex = 0;
        int secondIndex = 0;

        // Берём лыжника с меньшим временем из двух отсортированных групп.
        for (int i = 0; i < results.Length; i++)
        {
            if (secondIndex == secondGroup.Length ||
                (firstIndex < firstGroup.Length &&
                 firstGroup[firstIndex].Time <= secondGroup[secondIndex].Time))
            {
                results[i] = firstGroup[firstIndex];
                firstIndex++;
            }
            else
            {
                results[i] = secondGroup[secondIndex];
                secondIndex++;
            }
        }

        Console.WriteLine("Место  Фамилия         Группа  Время, с");

        for (int i = 0; i < results.Length; i++)
        {
            Console.WriteLine(
                $"{i + 1,-6} {results[i].Name,-15} {results[i].Group,-7} {results[i].Time}");
        }
    }
}
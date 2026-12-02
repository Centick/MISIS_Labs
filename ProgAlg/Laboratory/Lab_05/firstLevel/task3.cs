namespace Lab_06_firstLevel;

public static class Task3
{
    struct Result
    {
        public string Name;
        public int Votes;

        public Result(string name)
        {
            Name = name;
            Votes = 1;
        }
    }

    public static void Run()
    {
        string[] answers =
        {
            "Иванов", "Петров", "Иванов", "Сидоров",
            "Смирнов", "Петров", "Иванов", "Волков",
            "Соколов", "Сидоров", "Иванов", "Петров"
        };

        Result[] results = new Result[answers.Length];
        int candidateCount = 0;

        // Считаем, сколько раз встретилась каждая фамилия.
        for (int i = 0; i < answers.Length; i++)
        {
            int index = 0;

            while (index < candidateCount && results[index].Name != answers[i])
            {
                index++;
            }

            if (index == candidateCount)
            {
                results[index] = new Result(answers[i]);
                candidateCount++;
            }
            else
            {
                results[index].Votes++;
            }
        }

        // Ставим кандидатов с большим числом голосов выше.
        for (int i = 0; i < candidateCount - 1; i++)
        {
            for (int j = 0; j < candidateCount - 1 - i; j++)
            {
                if (results[j].Votes < results[j + 1].Votes)
                {
                    Result temp = results[j];
                    results[j] = results[j + 1];
                    results[j + 1] = temp;
                }
            }
        }

        for (int i = 1; i < 6 && i < candidateCount; i++)
        {
            double percent = results[i].Votes * 100.0 / answers.Length;
            Console.WriteLine($"{i}. {results[i].Name} — {percent:F2}%");
        }
    }
}
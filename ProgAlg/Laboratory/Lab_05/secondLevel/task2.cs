public class Task2
{
    struct Applicant
    {
        public string Name;
        public int[] Grades;

        public Applicant(string name, int[] grades)
        {
            Name = name;
            Grades = grades;
        }

        public bool Passed()
        {
            for (int i = 0; i < Grades.Length; i++)
            {
                if (Grades[i] == 2)
                {
                    return false;
                }
            }

            return true;
        }

        public double Average()
        {
            int sum = 0;

            for (int i = 0; i < Grades.Length; i++)
            {
                sum += Grades[i];
            }

            return (double)sum / Grades.Length;
        }
    }

    public static void Run()
    {
        // Оценки идут в порядке: математика, физика, русский язык.
        Applicant[] applicants =
        {
            new Applicant("Иванов", new int[] { 4, 3, 4 }),
            new Applicant("Петров", new int[] { 5, 2, 5 }),
            new Applicant("Сидоров", new int[] { 5, 4, 5 }),
            new Applicant("Смирнов", new int[] { 3, 3, 4 })
        };

        // Сортируем по убыванию среднего балла.
        for (int i = 0; i < applicants.Length - 1; i++)
        {
            for (int j = 0; j < applicants.Length - 1 - i; j++)
            {
                if (applicants[j].Average() < applicants[j + 1].Average())
                {
                    Applicant temp = applicants[j];
                    applicants[j] = applicants[j + 1];
                    applicants[j + 1] = temp;
                }
            }
        }

        Console.WriteLine($"{"Фамилия",-15} {"Средний балл",12}");

        for (int i = 0; i < applicants.Length; i++)
        {
            if (applicants[i].Passed())
            {
                Console.WriteLine($"{applicants[i].Name,-15} {applicants[i].Average(),12:F2}");
            }
        }
    }
}
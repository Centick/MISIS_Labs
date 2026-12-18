namespace Lab_06_firstLevel;

public class Task5
{
    struct Student
    {
        public string Name;
        public int Grade;
        public int MissedClasses;

        public Student(string name, int grade, int missedClasses)
        {
            Name = name;
            Grade = grade;
            MissedClasses = missedClasses;
        }
    }

    public static void Run()
    {
        Student[] students =
        {
            new Student("Иванов", 2, 4),
            new Student("Петров", 5, 1),
            new Student("Сидоров", 2, 7),
            new Student("Смирнов", 0, 9),
            new Student("Волков", 2, 2)
        };

        // Ставим студентов с большим числом пропусков выше.
        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = 0; j < students.Length - 1 - i; j++)
            {
                if (students[j].MissedClasses < students[j + 1].MissedClasses)
                {
                    Student temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }

        // Выводим только студентов с оценкой 2.
        for (int i = 0; i < students.Length; i++)
        {
            if (students[i].Grade == 2)
            {
                Console.WriteLine($"{students[i].Name} — пропусков: {students[i].MissedClasses}");
            }
        }
    }
}
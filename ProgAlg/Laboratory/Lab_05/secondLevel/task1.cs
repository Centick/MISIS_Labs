
public class Task1
{
    struct Student
    {
        public string Name;
        public int[] Grades;

        public Student(string name, int[] grades)
        {
            Name = name;
            Grades = grades;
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
        Student[] students =
        {
            new Student("Иванов", new int[] { 4, 5, 4, 3 }),
            new Student("Петров", new int[] { 5, 5, 4, 5 }),
            new Student("Сидоров", new int[] { 3, 4, 3, 4 }),
            new Student("Смирнов", new int[] { 4, 4, 5, 4 })
        };

        // Сортируем по убыванию среднего балла.
        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = 0; j < students.Length - 1 - i; j++)
            {
                if (students[j].Average() < students[j + 1].Average())
                {
                    Student temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }

        Console.WriteLine($"{"Фамилия",-15} {"Средний балл",12}");

        for (int i = 0; i < students.Length; i++)
        {
            double average = students[i].Average();

            if (average >= 4)
            {
                Console.WriteLine($"{students[i].Name,-15} {average,12:F2}");
            }
        }
    }
}
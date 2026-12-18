using System;

public class Task5
{
    struct Team
    {
        public string Name;
        public int Points;
        public int GoalsScored;
        public int GoalsConceded;

        public Team(string name)
        {
            Name = name;
            Points = 0;
            GoalsScored = 0;
            GoalsConceded = 0;
        }

        public void AddResult(int scored, int conceded)
        {
            GoalsScored += scored;
            GoalsConceded += conceded;

            if (scored > conceded)
            {
                Points += 3;
            }
            else if (scored == conceded)
            {
                Points++;
            }
        }

        public int GoalDifference()
        {
            return GoalsScored - GoalsConceded;
        }
    }

    struct Match
    {
        public int FirstTeam;
        public int SecondTeam;
        public int FirstGoals;
        public int SecondGoals;

        public Match(int firstTeam, int secondTeam, int firstGoals, int secondGoals)
        {
            FirstTeam = firstTeam;
            SecondTeam = secondTeam;
            FirstGoals = firstGoals;
            SecondGoals = secondGoals;
        }
    }

    public static void Run()
    {
        Team[] teams =
        {
            new Team("Сокол"),
            new Team("Вымпел"),
            new Team("Старт")
        };

        // Первые два числа — индексы команд, следующие два — счёт.
        Match[] matches =
        {
            new Match(0, 1, 3, 0),
            new Match(1, 2, 2, 0),
            new Match(2, 0, 1, 0),
            new Match(0, 1, 1, 1)
        };

        for (int i = 0; i < matches.Length; i++)
        {
            Match match = matches[i];

            teams[match.FirstTeam].AddResult(match.FirstGoals, match.SecondGoals);
            teams[match.SecondTeam].AddResult(match.SecondGoals, match.FirstGoals);
        }

        // Сначала сравниваем очки, при равенстве — разницу мячей.
        for (int i = 0; i < teams.Length - 1; i++)
        {
            for (int j = 0; j < teams.Length - 1 - i; j++)
            {
                if (teams[j].Points < teams[j + 1].Points ||
                    (teams[j].Points == teams[j + 1].Points &&
                     teams[j].GoalDifference() < teams[j + 1].GoalDifference()))
                {
                    Team temp = teams[j];
                    teams[j] = teams[j + 1];
                    teams[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("Место  Команда         Очки");

        int place = 1;

        for (int i = 0; i < teams.Length; i++)
        {
            // При равенстве очков и разницы мячей команды делят место.
            if (i > 0 && (teams[i].Points != teams[i - 1].Points ||
                          teams[i].GoalDifference() != teams[i - 1].GoalDifference()))
            {
                place = i + 1;
            }

            Console.WriteLine($"{place,-6} {teams[i].Name,-15} {teams[i].Points}");
        }
    }
}
using System;

internal class Program
{
    const int Size = 10;
    const int WinLength = 5;
    static int[,] field = new int[Size, Size];

    static void Main()
    {
        int moves = 0;
        View();

        while (true)
        {
            int player = moves % 2 + 1;
            char symbol = player == 1 ? 'X' : 'O';
            Console.WriteLine($"Ход {symbol}");

            Console.Write("Строка (1–10): ");
            var rowInput = Console.ReadLine();
            if (rowInput == null)
                return;

            Console.Write("Столбец (1–10): ");
            var colInput = Console.ReadLine();
            if (colInput == null)
                return;

            if (!int.TryParse(rowInput, out int row) ||
                !int.TryParse(colInput, out int col))
            {
                Console.WriteLine("Введите целые числа.");
                continue;
            }

            if (row < 1 || row > Size || col < 1 || col > Size)
            {
                Console.WriteLine("Координаты должны быть от 1 до 10.");
                continue;
            }

            // В массиве индексы начинаются с нуля.
            row--;
            col--;

            if (field[row, col] != 0)
            {
                Console.WriteLine("Клетка уже занята.");
                continue;
            }

            field[row, col] = player;
            moves++;

            bool won = Win(player);
            View();

            if (won)
            {
                Console.WriteLine($"Победил {symbol}!");
                break;
            }

            if (moves == Size * Size)
            {
                Console.WriteLine("Ничья!");
                break;
            }
        }
    }

    static void View()
    {
        Console.Write("   ");
        for (int col = 1; col <= Size; col++)
            Console.Write($"{col,3}");
        Console.WriteLine();

        for (int row = 0; row < Size; row++)
        {
            Console.Write($"{row + 1,3}");

            for (int col = 0; col < Size; col++)
            {
                char symbol = '-';
                if (field[row, col] == 1) symbol = 'X';
                if (field[row, col] == 2) symbol = 'O';
                if (field[row, col] == 3) symbol = '+';

                Console.Write($"{symbol,3}");
            }

            Console.WriteLine();
        }

        Console.WriteLine();
    }

    static bool Win(int player)
    {
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                if (field[row, col] != player)
                    continue;

                if (CheckLine(row, col, 0, 1, player) ||  // Горизонтально
                    CheckLine(row, col, 1, 0, player) ||  // Вертикально
                    CheckLine(row, col, 1, 1, player) ||  // Диагональ: \
                    CheckLine(row, col, 1, -1, player))   // Диагональ: /
                {
                    return true;
                }
            }
        }

        return false;
    }

    static bool CheckLine(int row, int col, int dr, int dc, int player)
    {
        int lastRow = row + (WinLength - 1) * dr;
        int lastCol = col + (WinLength - 1) * dc;

        if (lastRow < 0 || lastRow >= Size ||
            lastCol < 0 || lastCol >= Size)
        {
            return false;
        }

        for (int i = 0; i < WinLength; i++)
        {
            if (field[row + i * dr, col + i * dc] != player)
                return false;
        }

        for (int i = 0; i < WinLength; i++)
            field[row + i * dr, col + i * dc] = 3;

        return true;
    }
}
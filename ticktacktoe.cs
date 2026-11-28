using System;
class Program
{
    static char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
    static int player = 1; // 1 - X, 2 - O
    static int vbr;
    static int kto = 0; // 0 - игра идёт, 1 - победа, -1 - ничья
    static void Main()
    {
        do
        {
			// Проверка, кто ходит
			if (player % 2 == 0)
                Console.WriteLine("Ход игрока O");
            else
                Console.WriteLine("Ход игрока X");
            Console.Clear();
            Console.WriteLine();
            DrawBoard();
            // Ввод хода с проверкой
            bool validInput = false;
            do
            {
                Console.Write("Выберите клетку (1-9):\n");
                string input = Console.ReadLine();

                if (int.TryParse(input, out vbr) && vbr >= 1 && vbr <= 9)
                {
                    if (board[vbr - 1] != 'X' && board[vbr - 1] != 'O')
                    {
                        validInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Клетка уже занята! Попробуйте снова.");
                    }
                }
                else
                {
                    Console.WriteLine("Неверный ввод! Введите число от 1 до 9.");
                }
            } while (!validInput);
            // Ставим символ
            char mark = (player % 2 == 0) ? 'O' : 'X';
            board[vbr - 1] = mark;
            // Проверяем результат
            kto = CheckWin();
            player++;
        } while (kto == 0);
        Console.Clear();
        DrawBoard();
        if (kto == 1)
        {
            // Определяем победителя
            char winner = (player % 2 == 0) ? 'X' : 'O';
            Console.WriteLine($"\nПобедил игрок {winner}!");
        }
        else
        {
            Console.WriteLine("\nНичья!");
        }
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
    }
    // Отрисовка поля
    static void DrawBoard()
    {
        Console.WriteLine(" {0} | {1} | {2} ", board[0], board[1], board[2]);
        Console.WriteLine(" {0} | {1} | {2} ", board[3], board[4], board[5]);
        Console.WriteLine(" {0} | {1} | {2} ", board[6], board[7], board[8]);
        Console.WriteLine("");
		
    }
    // Проверка победы
    static int CheckWin()
    {
        // Победа по строкам
        if (board[0] == board[1] && board[1] == board[2]) return 1;
        if (board[3] == board[4] && board[4] == board[5]) return 1;
        if (board[6] == board[7] && board[7] == board[8]) return 1;
        // Победа по столбцам
        if (board[0] == board[3] && board[3] == board[6]) return 1;
        if (board[1] == board[4] && board[4] == board[7]) return 1;
        if (board[2] == board[5] && board[5] == board[8]) return 1;
        // Победа по диагоналям
        if (board[0] == board[4] && board[4] == board[8]) return 1;
        if (board[2] == board[4] && board[4] == board[6]) return 1;
        // Ничья 
        if (board[0] != '1' && board[1] != '2' && board[2] != '3' &&
            board[3] != '4' && board[4] != '5' && board[5] != '6' &&
            board[6] != '7' && board[7] != '8' && board[8] != '9')
            return -1;

        return 0; // Игра продолжается
    }
}
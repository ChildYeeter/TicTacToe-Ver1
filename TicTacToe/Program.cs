Console.Title = "TicTacToe";

Game test = new();
test.StartGame();
Console.WriteLine("To exit, press any key");
Console.ReadKey(true);




public class Board
{
    public static char[] num = new char[10] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' }; 
    
    public static void GenerateBoard()
    {
        Console.WriteLine($" {num[7]} | {num[8]} | {num[9]}");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {num[4]} | {num[5]} | {num[6]}");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {num[1]} | {num[2]} | {num[3]}");
    }
}

public class Player
{
    public void GetInputPx()
    {
        Console.Clear();
        Console.WriteLine("Player X, it's your turn!");
        Board.GenerateBoard();
        Console.WriteLine("What square do you want to play in?\n");
        byte choice = Convert.ToByte(Console.ReadLine());
        
        //initializing an integer 'i' to 0, and that i will basically be responsible to make sure our input matches the char array character number via a loop
        /*int i = 0;
        while (true)
        {
            i++;
            if (i == choice) break;
        }
        **why did i do this now?*/
        //int i = choice;

        if ((Board.num[choice] != 'x' && Board.num[choice] != 'o'))
        {
            Board.num[choice] = 'x';
        }

        else 
            Console.WriteLine("That's an incorrect input, try again!");
    }

    public void GetInputPo()
    {
        Console.Clear();
        Console.WriteLine("Player O, it's your turn!");
        
        Board.GenerateBoard();
        Console.WriteLine("What square do you want to play in?\n");

        byte choice = Convert.ToByte(Console.ReadLine());

        while (true)
        {

            //same reason as above, **and again- just why?
            //int i = choice;

            if ((Board.num[choice] != 'x' && Board.num[choice] != 'o'))
            {
                Board.num[choice] = 'o';
                break;
            }
            else 
                Console.WriteLine("That's an incorrect input, try again!");
        }


    }
}

public class GameOutcome
{
    //def not the best way to do this, but my current skill level acts as a barrier rn, i will have to re-do this one later, it just works for now
    public static int GetOutcome()
    {
        if ((Board.num[1] == 'o' && Board.num[2] == 'o' && Board.num[3] == 'o') || (Board.num[4] == 'o' && Board.num[5] == 'o' && Board.num[6] == 'o') ||
            (Board.num[7] == 'o' && Board.num[8] == 'o' && Board.num[9] == 'o') || (Board.num[1] == 'o' && Board.num[4] == 'o' && Board.num[7] == 'o') ||
            (Board.num[2] == 'o' && Board.num[5] == 'o' && Board.num[8] == 'o') || (Board.num[3] == 'o' && Board.num[6] == 'o' && Board.num[9] == 'o') ||
            (Board.num[7] == 'o' && Board.num[5] == 'o' && Board.num[3] == 'o') || (Board.num[1] == 'o' && Board.num[5] == 'o' && Board.num[9] == 'o'))
        {
            return 1;
        }
        else if ((Board.num[1] == 'x' && Board.num[2] == 'x' && Board.num[3] == 'x') || (Board.num[4] == 'x' && Board.num[5] == 'x' && Board.num[6] == 'x') ||
            (Board.num[7] == 'x' && Board.num[8] == 'x' && Board.num[9] == 'x') || (Board.num[1] == 'x' && Board.num[4] == 'x' && Board.num[7] == 'x') ||
            (Board.num[2] == 'x' && Board.num[5] == 'x' && Board.num[8] == 'x') || (Board.num[3] == 'x' && Board.num[6] == 'x' && Board.num[9] == 'x') ||
            (Board.num[7] == 'x' && Board.num[5] == 'x' && Board.num[3] == 'x') || (Board.num[1] == 'x' && Board.num[5] == 'x' && Board.num[9] == 'x'))
        {
            return 2;
        }
        else if (Board.num[1] != ' ' & Board.num[2] != ' ' & Board.num[3] != ' ' & Board.num[4] != ' ' & Board.num[5] != ' ' & Board.num[6] != ' ' &
                 Board.num[7] != ' ' & Board.num[8] != ' ' & Board.num[9] != ' ')
        {
            return 3;
        }
        else
        {
            return 4;
        }
    }
}


public class Game
{
    public void StartGame()
    {
        //again, i am repeating my code a lot here, needs to re-do it at a later time, it works for now tho ig
        Player test = new Player();
        for(int i = 0; i < 9; i++) 
        {
            test.GetInputPx();
            if (GameOutcome.GetOutcome() == 1)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Clear();
                Console.WriteLine("Player O wins!!");
                Console.Beep();
                Console.ForegroundColor= ConsoleColor.White;
                Console.WriteLine();
                
                Board.GenerateBoard();
                break;
            }
            else if (GameOutcome.GetOutcome() == 2)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Clear();
                Console.Beep();
                Console.WriteLine("Player X wins!!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                
                Board.GenerateBoard();
                break;
            }
            else if (GameOutcome.GetOutcome() == 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Clear();
                Console.WriteLine("It's a draw!");
                Console.Beep();
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine();
                
                Board.GenerateBoard();
                break;
            }

            test.GetInputPo();
            if (GameOutcome.GetOutcome() == 1)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Clear();
                Console.WriteLine("Player O wins!!");
                Console.Beep();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                
                Board.GenerateBoard();
                break;
            }
            else if (GameOutcome.GetOutcome() == 2)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Clear();
                Console.Beep();
                Console.WriteLine("Player X wins!!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                
                Board.GenerateBoard();
                break;
            }

            else if (GameOutcome.GetOutcome() == 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Clear();
                Console.WriteLine("It's a draw!");
                Console.Beep();
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine();
                
                Board.GenerateBoard();
                break;
            }
        }
    }
}
/*
    Hangman game.
    1) Choose roles: One player is the word setter; the other(s) are the guessers.
    2) Pick a secret word/phrase: The setter chooses a word (or phrase) and keeps it hidden.
    3) Draw blanks: The setter writes a blank for each letter (and usually shows spaces/punctuation if it’s a phrase).
    4) Guess letters: Guessers take turns guessing one letter at a time.
    5) If the letter is in the word: The setter fills in that letter everywhere it appears.
    6) If the letter is not in the word: The setter counts it as a wrong guess and adds one part of the hangman drawing (or marks one strike).
    7) Win condition: Guessers win by revealing all letters before the drawing is completed.
    8) Lose condition: Guessers lose if they hit the maximum number of wrong guesses (i.e., the hangman is fully drawn).
*/
using System.ComponentModel.Design.Serialization;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

class Program()
{
    //Game start introduction. 
    //User inputs the answer to the Hangman Game.
    //Returns input as char array
    public static char[] Intro()
    {
        Console.WriteLine("*****  HANGMAN GAME!  *****");
        Console.WriteLine("**                       **");
        Console.WriteLine("**  Enter Word to Start  **");
        Console.WriteLine("**                       **");
        Console.WriteLine("***************************");
        string secretWord = Console.ReadLine() ?? string.Empty;
        
        char[] answerArray = secretWord.ToCharArray();
        //char[] currentGame = new char[guessArray.Length-1];

        return answerArray;
    }

    //User input for guessing characters of the answer. 
    public static char PlayerGuess()
    {   
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine("Enter a letter guess: ");
        string guess = Console.ReadLine() ?? string.Empty;
        char g = Char.Parse(guess);

        return g;
    }


    //Checks the guess agaisnt the answer. Displays the current guessed letters of the answer as a string. 
    public static bool CheckGuess(char[] answerArray, char guess)
    {
        for(int i = 0; i < answerArray.Length; i++)
        {
            if (answerArray[i] == guess)
            {
                return true;
            }
        }
        return false;
    }

    //ConstructGuess takes answer and guessed char arrays and checks them against the guessed character. 
    //ConstructGuess returs true if the guess was a correct guess, returns false if the guess was not in the answer. 
    //The guessed char array is updated with correct guesses.
    public static bool ConstructGuess(char[] answerArray, char[] guessedArray, char guess)
    {
        if(answerArray.Contains(guess))
        {
            for(int i = 0; i < answerArray.Length; i++)
            {
                if(answerArray[i] == guess)
                {
                    guessedArray[i] = answerArray[i];
                }
            }
            return true;
        }
        else
        {
            return false;
        }
    }

    //simple helper method to convert char array to string. 
    public static string GuessToString(char[] guessedArr)
    {
        string guess = new string(guessedArr);
        return guess;
    }
    

    //DrawHangman displays the stage of the hangman game based on the index passed in.
    //index 0 is the start of game
    //index 6 is the end of game
    public static void DrawHangman(int index)
    {
        string[] hangman = {"\n +---+ \n |   |\n     |\n     |\n     |\n     |\n========",
                            "\n +---+ \n |   |\n O   |\n     |\n     |\n     |\n========",
                            "\n +---+ \n |   |\n O   |\n |   |\n     |\n     |\n========",
                            "\n +---+ \n |   |\n O   |\n/|   |\n     |\n     |\n========",
                            "\n +---+ \n |   |\n O   |\n/|\\  |\n     |\n     |\n========",
                            "\n +---+ \n |   |\n O   |\n/|\\  |\n/    |\n     |\n========",
                            "\n +---+ \n |   |\n O   |\n/|\\  |\n/ \\  |\n     |\n========"};

        string currentHangman = hangman[index];

        Console.WriteLine("");
        Console.WriteLine(""); 
        Console.WriteLine(currentHangman);
    }
    
    //simple method that displays a message based on the outcome of the hangman game.
    public static void EndTheGame(string answer, bool outcome)
    {
        if (outcome)
        {
            Console.WriteLine("");
            Console.WriteLine("-*-*-*-*-*-*- WINNER! -*-*-*-*-*-*-");
            Console.WriteLine("The word: {0}", answer);
        }
        else
        {
            Console.WriteLine("_________YOU LOSE!_________");
            Console.WriteLine("The word: {0}", answer);
        }
    }

    public static void Main(string[] args)
    {
        //Initialization of char arrarys that display the current guessed letters. 
        //guessedArr initializes to the length of the answer, then defaults to '-' chars. 
        char[] answerArr = Intro();
        char[] guessedArr = new char[answerArr.Length];
        int currentStage = 0;
        const int endGame = 6; 
        
        for(int i = 0; i < guessedArr.Length; i++)
        {
            guessedArr[i] = '-';
        }
        
        while(currentStage < endGame)
        {
            bool round = ConstructGuess(answerArr, guessedArr, PlayerGuess());
            if (!round)
            {
                Console.WriteLine("");
                Console.WriteLine("************************************");
                currentStage++;
                DrawHangman(currentStage);
                Console.WriteLine("Incorrect!");
                Console.WriteLine(GuessToString(guessedArr));
                Console.WriteLine("");  
                Console.WriteLine("The current stage is {0}", currentStage);
                Console.WriteLine("************************************");
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("************************************");
                DrawHangman(currentStage);
                Console.WriteLine("Correct!");
                Console.WriteLine(GuessToString(guessedArr));
                Console.WriteLine("");
                Console.WriteLine("The current stage is {0}", currentStage);
                Console.WriteLine("************************************");
            }

            if (!guessedArr.Contains('-'))
            {
                EndTheGame(GuessToString(guessedArr), true);
                break;
            }

            if(currentStage == 6)
            {
                EndTheGame(GuessToString(guessedArr), false);
            }
        }
        
    }
}


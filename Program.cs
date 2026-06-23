using System;
using System.Collections.Generic;

namespace QuizApp
{
    // An 'enum' is a fixed set of named values. Here: how hard a question is.
    enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    // Each Question holds its text, the answer options, the index of the correct one,
    // and its difficulty.
    class Question
    {
        public string Text { get; set; }
        public string[] Options { get; set; }
        public int CorrectIndex { get; set; }
        public Difficulty Level { get; set; }

        public Question(string text, string[] options, int correctIndex, Difficulty level)
        {
            Text = text;
            Options = options;
            CorrectIndex = correctIndex;
            Level = level;
        }
    }

    // Project 7 — Quiz App
    // Goal: a List of OBJECTS, an enum, arrays inside objects, and keeping score in a loop.
    class Program
    {
        static void Main()
        {
            // A list of questions, created with a collection initializer.
            List<Question> quiz = new List<Question>
            {
                new Question("Which symbols start a C# comment line?",
                    new[] { "#", "//", "--" }, 1, Difficulty.Easy),
                new Question("Which type holds whole numbers?",
                    new[] { "int", "string", "bool" }, 0, Difficulty.Easy),
                new Question("Which collection can grow and shrink?",
                    new[] { "array", "List<T>", "const" }, 1, Difficulty.Medium),
            };

            int score = 0;

            foreach (Question q in quiz)
            {
                Console.WriteLine();
                Console.WriteLine($"[{q.Level}] {q.Text}");

                // Show options as 1, 2, 3 even though the array is 0-based.
                for (int i = 0; i < q.Options.Length; i++)
                {
                    Console.WriteLine($"  {i + 1}) {q.Options[i]}");
                }

                Console.Write("Your answer (number): ");
                if (int.TryParse(Console.ReadLine(), out int answer) && answer - 1 == q.CorrectIndex)
                {
                    Console.WriteLine("Correct!");
                    score++;
                }
                else
                {
                    Console.WriteLine($"Wrong. Correct answer: {q.Options[q.CorrectIndex]}");
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Final score: {score} / {quiz.Count}");
        }
    }
}

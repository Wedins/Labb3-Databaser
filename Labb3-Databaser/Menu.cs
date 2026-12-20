using Labb3_Databaser.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb3_Databaser
{
    internal class Menu
    {
        public void ShowMainMenu()
        {
            bool isRunning = true;

            School student = new School();

            while (isRunning)
            {

                Console.WriteLine("\n1. Hämta alla studenter" +
                   "\n2. Hämta alla studenter i en viss klass" +
                   "\n3. Lägg till ny student." +
                   "\n4. Hämta personal" +
                   "\n5. Lägg till ny personal" +
                   "\n6. Avsluta");

                int userInput;

                int.TryParse(Console.ReadLine(), out userInput);
                Console.Clear();
                switch (userInput)
                {
                    case 1:
                        Console.Clear();
                        student.GetStudents();
                        break;

                    case 2:
                        Console.Clear();
                        student.SortStudents();
                        break;

                    case 3:
                        Console.Clear();
                        student.AddStudent();
                        break;

                    case 4:
                        Console.Clear();
                        student.GetStaff();
                        break;

                    case 5:
                        Console.Clear();
                        student.AddStaff();
                        break;

                    case 6:
                        isRunning = false;
                        break;

                    default:

                        break;
                }
            }
        }
    }
}

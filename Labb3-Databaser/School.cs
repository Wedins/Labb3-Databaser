using Labb3_Databaser.Data;
using Labb3_Databaser.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb3_Databaser
{
    internal class School
    {
        public void GetStudents()
        {
            using var context = new SchoolDbContext();
            var student = context.Students.ToList();
            Console.WriteLine("\n1. Se studenter sorterade efter förnamn." +
                       "\n2. Se studenter sorterade efter efternamn.");

            int.TryParse(Console.ReadLine(), out int userInput);

            switch (userInput)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("\n1. Se stigande ordning" +
                "\n2. Se fallande.");
                    int.TryParse(Console.ReadLine(), out userInput);

                    switch (userInput)
                    {
                        case 1:
                            Console.Clear();
                            student = context.Students.OrderByDescending(students => students.FirstName).ToList();

                            foreach (var s in student)
                            {
                                Console.WriteLine($"{s.StudentId}. {s.FirstName}. {s.LastName}");
                            }
                            break;

                        case 2:
                            Console.Clear();
                            student = context.Students.OrderBy(students => students.FirstName).ToList();

                            foreach (var s in student)
                            {
                                Console.WriteLine($"{s.StudentId}. {s.FirstName}. {s.LastName}");
                            }
                            break;
                    }
                    break;

                case 2:
                    Console.Clear();
                    Console.WriteLine("\n1. Se stigande ordning" +
            "\n2. Se fallande.");
                    int.TryParse(Console.ReadLine(), out userInput);

                    switch (userInput)
                    {
                        case 1:
                            Console.Clear();
                            var studentLast = context.Students.OrderByDescending(students => students.LastName).ToList();

                            foreach (var s in studentLast)
                            {
                                Console.WriteLine($"{s.StudentId}. {s.LastName}. {s.FirstName}");
                            }
                            break;

                        case 2:
                            Console.Clear();
                            student = context.Students.OrderBy(students => students.LastName).ToList();

                            foreach (var s in student)
                            {
                                Console.WriteLine($"{s.StudentId}. {s.LastName}. {s.FirstName}");
                            }
                            break;
                    }
                    break;
            }
        }
        public void SortStudents()
        {
            using var context = new SchoolDbContext();

            var classes = context.Classes.ToList();

            foreach (var c in classes)
            {
                Console.WriteLine($"{c.ClassId}. {c.Class1}");
            }

            Console.WriteLine("Välj klassen du vill se");

            int.TryParse(Console.ReadLine(), out int userInput);

            var filteredStudents = context.Students.Where(Student => Student.ClassId == userInput);

            foreach (var s in filteredStudents)
            {
                Console.WriteLine($"{s.FirstName} {s.LastName}");
            }
            ReturnToMainMenu();
        }
        public void AddStudent()
        {
            Console.Write("\nSkriv in följande information" +
                "\nFörnamn: ");
            string userFirstName = Console.ReadLine() ?? "";

            Console.Write("\nEfternamn: ");
            string userLastName = Console.ReadLine() ?? "";

            Console.Write("\nÅlder: ");
            if (!int.TryParse(Console.ReadLine(), out int userAge))
            {
                Console.WriteLine("Åldern måste vara ett heltal.");
                return;
            }

            Console.Write("\nPersonnummer: ");
            string userSocialNumber = Console.ReadLine() ?? "";

            Console.Write("\nKlass Id: ");
            if (!int.TryParse(Console.ReadLine(), out int userClassId))
            {
                Console.WriteLine("Ogiltigt");
                return;
            }

            using var context = new SchoolDbContext();

            Student student = new Student()
            {
                FirstName = userFirstName,
                LastName = userLastName,
                Age = userAge,
                SocialNumber = userSocialNumber,
                ClassId = userClassId
            };

            context.Students.Add(student);
            context.SaveChanges();
            Console.WriteLine($"Eleven sparades med ID {student.StudentId}.");
            ReturnToMainMenu();
        }

        public void GetStaff()
        {
            using var context = new SchoolDbContext();

            Console.WriteLine("\n1. Alla anställda" +
                "\n2. Särskild kategori av anställda.");

            int.TryParse(Console.ReadLine(), out int userInput);

            switch (userInput)
            {
                case 1:
                    Console.Clear();
                    var allStaff = context.Staff.OrderBy(allStaff => allStaff.StaffRole).ToList();
                    foreach (var s in allStaff)
                    {
                        Console.WriteLine($"{s.StaffRole}. {s.FirstName} {s.LastName}");
                    }
                    ReturnToMainMenu();
                    break;

                case 2:
                    Console.Clear();
                    bool isRunning = true;

                    while (isRunning)
                    {
                        Console.WriteLine("Vilka anställda vill du se?");

                        string userRole = Console.ReadLine() ?? "";
                        userRole = userRole.ToUpper();

                        var staff = context.Staff.Where(Staff => Staff.StaffRole == userRole).ToList();
                        
                        Console.Clear();
                        if (staff.Count == 0)
                        {
                            Console.WriteLine("Ogiltigt!" +
                                "Vänligen skriv in igen");
                        }

                        else
                        {
                            foreach (var s in staff)
                            {
                                Console.WriteLine($"{s.StaffRole}. {s.FirstName} {s.LastName}");
                            }
                            isRunning = false;
                        }
                    }
                    ReturnToMainMenu();
                    break;
            }
        }
        public void AddStaff()
        {
            Console.Write("\nSkriv in följande information" +
          "\nFörnamn: ");
            string staffFirstName = Console.ReadLine() ?? "";

            Console.Write("\nEfternamn: ");
            string staffLastName = Console.ReadLine() ?? "";

            Console.Write("\nRoll: ");
            string staffRole = Console.ReadLine() ?? "";

            using var context = new SchoolDbContext();

            Staff staff = new Staff()
            {
                FirstName = staffFirstName,
                LastName = staffLastName,
                StaffRole = staffRole,
            };

            context.Staff.Add(staff);
            context.SaveChanges();
            Console.WriteLine($"Anställd sparades med ID {staff.StaffId}.");
            ReturnToMainMenu();
        }
        public void ReturnToMainMenu()
        {
            Console.WriteLine("Tryck på valfri knapp för att återgå till huvudmeny.");
            Console.ReadKey();
            Console.Clear();
        }
    }
}

using System;
using System.Threading.Tasks;
using UniversityApp.Models;
using UniversityApp.Services;

// Додайте ці using, щоб класи були доступні
using UniversityApp.Data;
using UniversityApp.Interfaces;


class Program
{
    // Робимо Main асинхронним, щоб використовувати 'await'
    static async Task Main(string[] args)
    {
        Console.WriteLine("Запускаємо додаток...");

   
        string connectionString = "Server=LAPTOP-KPQDMGDB\\SQLEXPRESS;Database=lab1;Trusted_Connection=True;TrustServerCertificate=True;";

   
        var studentService = new StudentService(connectionString, adminUserId: 1);

        // --- 3. Готуємо дані для нового студента ---
        var newStudent = new Student
        {
            Login = "petro123", // Має бути унікальним
            Email = "petro@univer.com", // Має бути унікальним
            FirstName = "Петро",
            LastName = "Петренко",
            StudentCardID = "PB123456" // Має бути унікальним
        };

        // ID групи, куди його зарахувати. 
        // (На Кроці 1 ми створили групу 'ПІ-101', її ID = 1)
        int targetGroupId = 0;

        // --- 4. Викликаємо наш сервіс ---
        try
        {
            Console.WriteLine($"Реєструємо студента {newStudent.FirstName}...");

            await studentService.RegisterAndVerifyStudentAsync(newStudent, targetGroupId);

            Console.WriteLine("УСПІХ! Студента зареєстровано та перевірено через View.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ПОМИЛКА! Стався збій: {ex.Message}");
             Console.WriteLine(ex.StackTrace); // Розкоментуйте для деталей
        }

        Console.WriteLine("\nНатисніть Enter для виходу...");
        Console.ReadLine();
    }
}
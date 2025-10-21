using Dapper;
using System;
using System.Threading.Tasks;
using UniversityApp.Data;
using UniversityApp.Interfaces;
using UniversityApp.Models;

namespace UniversityApp.Services
{
    // Рівень бізнес-логіки
    public class StudentService
    {
        private readonly string _connectionString;
        private readonly int _adminUserId; // ID адміна, що виконує дію

        // Оновлений конструктор
        public StudentService(string connectionString, int adminUserId)
        {
            _connectionString = connectionString;
            _adminUserId = adminUserId;
        }

        // Логіка, що працює з декількома сутностями
        public async Task RegisterAndVerifyStudentAsync(Student newStudentData, int targetGroupId)
        {
            // Створюємо Unit of Work
            using (var uow = new UnitOfWork(_connectionString))
            {
                try
                {
                    // 1. Починаємо транзакцію
                    uow.BeginTransaction();

                    // 2. Встановлюємо ID користувача в SESSION_CONTEXT
                    // (Це потрібно для тригерів, якщо вони використовуються)
                    await uow.Connection.ExecuteAsync(
                        "EXEC sp_set_session_context N'UserID', @CurrentUserID",
                        new { CurrentUserID = _adminUserId },
                        uow.Transaction
                    );

                    // 3. РОБОТА З РЕПОЗИТОРІЄМ 1 (Students)
                    // Виклик SP 'sp_AddStudent'
                    string fakePasswordHash = "hashed_password_123";

                    int newStudentId = await uow.Students.AddStudentAsync(
                        newStudentData,
                        fakePasswordHash,
                        targetGroupId,
                        _adminUserId
                    );

                    Console.WriteLine($"Студента створено з ID: {newStudentId}");

                    // 4. РОБОТА З РЕПОЗИТОРІЄМ 2 (або тим самим)
                    // Читаємо дані студента з View 'vw_ActiveStudents'
                    var createdStudentDetails = await uow.Students.GetStudentDetailsByIdAsync(newStudentId);

                    if (createdStudentDetails == null)
                    {
                        throw new Exception("Щойно створеного студента не знайдено у View!");
                    }

                    Console.WriteLine($"Перевірка: {createdStudentDetails.FirstName} {createdStudentDetails.LastName} зарахований до групи {createdStudentDetails.GroupName}.");

                    // 5. Завершення транзакції
                    uow.Commit();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}. Відкат транзакції.");
                    uow.Rollback();
                    throw; // Передаємо помилку далі
                }
            }
        }
    }
}
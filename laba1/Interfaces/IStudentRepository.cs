using System.Threading.Tasks;
using UniversityApp.Models;

namespace UniversityApp.Interfaces
{
    // Інтерфейс репозиторію
    public interface IStudentRepository
    {
        // Використання SP для додавання
        Task<int> AddStudentAsync(Student student, string passwordHash, int initialGroupId, int createdByUserId);

        // Використання View для читання
        Task<StudentDetails> GetStudentDetailsByIdAsync(int studentId);

        // Використання SP для "видалення"
        Task SoftDeleteStudentAsync(int studentId, int modifiedByUserId);
    }
}
using Dapper;
using System.Data;
using System.Threading.Tasks;
using UniversityApp.Interfaces;
using UniversityApp.Models;

namespace UniversityApp.Data
{
    // Реалізація репозиторію
    public class StudentRepository : IStudentRepository
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        public StudentRepository(IDbConnection connection, IDbTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
        }

        public async Task<int> AddStudentAsync(Student student, string passwordHash, int initialGroupId, int createdByUserId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Login", student.Login);
            parameters.Add("@PasswordHash", passwordHash);
            parameters.Add("@Email", student.Email);
            parameters.Add("@FirstName", student.FirstName);
            parameters.Add("@LastName", student.LastName);
            parameters.Add("@StudentCardID", student.StudentCardID);
            parameters.Add("@InitialGroupID", initialGroupId);
            parameters.Add("@CreatingUserID", createdByUserId);

            // Виклик нашої збереженої процедури
            return await _connection.ExecuteScalarAsync<int>(
                "sp_AddStudent",
                parameters,
                transaction: _transaction,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task SoftDeleteStudentAsync(int studentId, int modifiedByUserId)
        {
            // Виклик SP
            await _connection.ExecuteAsync(
                "sp_DeleteStudent",
                new { StudentID = studentId, ModifiedByUserID = modifiedByUserId },
                transaction: _transaction,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<StudentDetails> GetStudentDetailsByIdAsync(int studentId)
        {
            // Читання з нашого View
            string sql = "SELECT * FROM vw_ActiveStudents WHERE StudentID = @StudentID";

            return await _connection.QuerySingleOrDefaultAsync<StudentDetails>(
                sql,
                new { StudentID = studentId },
                transaction: _transaction
            );
        }
    }
}
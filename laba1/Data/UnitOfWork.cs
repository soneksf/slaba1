using Microsoft.Data.SqlClient; // Використовуємо новий драйвер
using System.Data;
using UniversityApp.Interfaces;

namespace UniversityApp.Data
{
    // Реалізація Unit of Work (спрощена версія)
    public class UnitOfWork : IUnitOfWork
    {
        public IDbConnection Connection { get; private set; }
        public IDbTransaction Transaction { get; private set; }

        public IStudentRepository Students { get; private set; }

        public UnitOfWork(string connectionString)
        {
            Connection = new SqlConnection(connectionString);
            Connection.Open();

            // Ініціалізуємо репозиторії, передаючи їм з'єднання
            // Вони будуть використовувати транзакцію, коли вона почнеться
            Students = new StudentRepository(Connection, Transaction);
        }

        public void BeginTransaction()
        {
            Transaction = Connection.BeginTransaction();

            // **Важливо**: Оновити транзакцію у вже створених репозиторіях
            Students = new StudentRepository(Connection, Transaction);
        }

        public void Commit()
        {
            try
            {
                Transaction?.Commit();
            }
            catch
            {
                Transaction?.Rollback();
                throw;
            }
            finally
            {
                Transaction?.Dispose();
                Transaction = null;
            }
        }

        public void Rollback()
        {
            Transaction?.Rollback();
            Transaction?.Dispose();
            Transaction = null;
        }

        public void Dispose()
        {
            Transaction?.Dispose();
            Connection?.Dispose();
        }
    }
}
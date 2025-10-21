using System;
using System.Data;

namespace UniversityApp.Interfaces
{
    // Інтерфейс Unit of Work
    public interface IUnitOfWork : IDisposable
    {
        IDbConnection Connection { get; }
        IDbTransaction Transaction { get; }

        IStudentRepository Students { get; }
        // Тут могли б бути інші репозиторії, напр. IGroupRepository Groups { get; }

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
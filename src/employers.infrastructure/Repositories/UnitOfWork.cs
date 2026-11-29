using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using employers.domain.Interfaces.Repositories;
using employers.domain.Interfaces.Repositories.Departament;
using employers.domain.Interfaces.Repositories.Employers;
using employers.domain.Interfaces.Repositories.Occupation;
using employers.domain.Interfaces.Repositories.UserAuth;
using employers.infrastructure.Repositories.Departament;
using employers.infrastructure.Repositories.Employer;
using employers.infrastructure.Repositories.Occupation;
using employers.infrastructure.Repositories.UserAuth;

namespace employers.infrastructure.Repositories;

[ExcludeFromCodeCoverage]
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IDbConnection _connection;
    private readonly IDbTransaction _dbTransaction;
    private bool _isDisposed;

    public UnitOfWork(IDbConnection connection,
        IDbTransaction dbTransaction)
    {
        _connection = connection;
        _dbTransaction = dbTransaction;

        DepartmentRepository = new DepartmentRepository(_connection, _dbTransaction);
        EmployerRepository = new EmployerRepository(_connection, _dbTransaction);
        OccupationRepository = new OccupationRepository(_connection, _dbTransaction);
        UserAuthRepository = new UserAuthRepository(_connection, _dbTransaction);
        UserRepository = new UserRepository(_connection, _dbTransaction);
    }

    public IDepartmentRepository DepartmentRepository { get; }
    public IEmployerRepository EmployerRepository { get; }
    public IOccupationRepository OccupationRepository { get; }
    public IUserAuthRepository UserAuthRepository { get; }
    public IUserRepository UserRepository { get; }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public void Transaction()
    {
        _dbTransaction.Commit();
    }

    private void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            if (disposing)
            {
                _connection?.Dispose();
                _dbTransaction?.Dispose();
            }
        }
    }

    ~UnitOfWork()
    {
        Dispose(false);
    }
}
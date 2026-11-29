using System.Data;
using ServiceStack.OrmLite;
using ServiceStack.OrmLite.Sqlite;

namespace employer.repository.tests.Base;

internal class InMemoryDataBase
{
    private readonly OrmLiteConnectionFactory dbFactory =
        new(":memory:", SqliteOrmLiteDialectProvider.Instance);

    public IDbConnection DbConnection()
    {
        return dbFactory.OpenDbConnection();
    }

    public void Insert<T>(T item)
    {
        using var db = DbConnection();
        db.CreateTableIfNotExists<T>();
        db.Insert(item);
    }
}
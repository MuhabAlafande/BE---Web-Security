using Microsoft.Data.Sqlite;

namespace University_Library_Portal;

public static class DbHelper
{
    private const string ConnectionString = "Data Source=vulndb.sqlite;";

    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection(ConnectionString);
    }
}
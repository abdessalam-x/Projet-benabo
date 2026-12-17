using Benabo.Web.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Benabo.Tests;

/// <summary>Base SQLite en mémoire, recréée pour chaque test.</summary>
public abstract class BaseDeTest : IDisposable
{
    private readonly SqliteConnection _connexion;
    protected BenaboDbContext Db { get; }

    protected BaseDeTest()
    {
        _connexion = new SqliteConnection("Data Source=:memory:");
        _connexion.Open();
        Db = new BenaboDbContext(new DbContextOptionsBuilder<BenaboDbContext>().UseSqlite(_connexion).Options);
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _connexion.Dispose();
        GC.SuppressFinalize(this);
    }
}

using HarborCoffee.Models;
using HarborCoffee.Services;
using Microsoft.Data.Sqlite;

namespace HarborCoffee.Web.Data;

/// <summary>
/// The website's SQLite database: the menu and the messages sent from the Visit page.
/// It lives on the server only. Visitors' browsers never see the connection string or the queries.
/// </summary>
public sealed class CoffeeDatabase(string connectionString)
{
    SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    /// <summary>Creates the tables, and fills the menu the first time.</summary>
    public void EnsureCreated()
    {
        using var db = Open();
        Execute(db, """
            CREATE TABLE IF NOT EXISTS coffees (
                id INTEGER PRIMARY KEY, name TEXT NOT NULL, origin TEXT NOT NULL, roast TEXT NOT NULL,
                notes TEXT NOT NULL, description TEXT NOT NULL, price_cents INTEGER NOT NULL);
            CREATE TABLE IF NOT EXISTS messages (
                id INTEGER PRIMARY KEY AUTOINCREMENT, name TEXT NOT NULL, email TEXT NOT NULL,
                text TEXT NOT NULL, sent_utc TEXT NOT NULL);
            """);

        using var count = db.CreateCommand();
        count.CommandText = "SELECT COUNT(*) FROM coffees";
        if ((long)count.ExecuteScalar()! > 0) return;

        foreach (var c in SampleCoffeeMenu.Coffees)
        {
            using var insert = db.CreateCommand();
            insert.CommandText = "INSERT INTO coffees VALUES ($id, $name, $origin, $roast, $notes, $description, $price)";
            insert.Parameters.AddWithValue("$id", c.Id);
            insert.Parameters.AddWithValue("$name", c.Name);
            insert.Parameters.AddWithValue("$origin", c.Origin);
            insert.Parameters.AddWithValue("$roast", c.Roast);
            insert.Parameters.AddWithValue("$notes", c.Notes);
            insert.Parameters.AddWithValue("$description", c.Description);
            insert.Parameters.AddWithValue("$price", (long)(c.Price * 100));
            insert.ExecuteNonQuery();
        }
    }

    public IReadOnlyList<Coffee> GetCoffees(int? id = null)
    {
        using var db = Open();
        using var query = db.CreateCommand();
        query.CommandText = "SELECT id, name, origin, roast, notes, description, price_cents FROM coffees"
            + (id is null ? " ORDER BY id" : " WHERE id = $id");
        if (id is not null) query.Parameters.AddWithValue("$id", id);

        var coffees = new List<Coffee>();
        using var reader = query.ExecuteReader();
        while (reader.Read())
            coffees.Add(new Coffee(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                reader.GetString(4), reader.GetString(5), reader.GetInt64(6) / 100m));
        return coffees;
    }

    public void AddMessage(Message message)
    {
        using var db = Open();
        using var insert = db.CreateCommand();
        insert.CommandText = "INSERT INTO messages (name, email, text, sent_utc) VALUES ($name, $email, $text, $sent)";
        insert.Parameters.AddWithValue("$name", message.Name);
        insert.Parameters.AddWithValue("$email", message.Email);
        insert.Parameters.AddWithValue("$text", message.Text);
        insert.Parameters.AddWithValue("$sent", DateTime.UtcNow.ToString("O"));
        insert.ExecuteNonQuery();
    }

    static void Execute(SqliteConnection db, string sql)
    {
        using var command = db.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}

/// <summary>The menu, read from the database. Replaces the app's built-in menu on the website.</summary>
public sealed class DatabaseCoffeeMenu(CoffeeDatabase database) : ICoffeeMenu
{
    public Task<IReadOnlyList<Coffee>> GetAllAsync() => Task.Run(() => database.GetCoffees());

    public Task<Coffee?> GetAsync(int id) => Task.Run(() => database.GetCoffees(id).FirstOrDefault());
}

/// <summary>Messages from the Visit page, stored in the database.</summary>
public sealed class DatabaseMessageInbox(CoffeeDatabase database) : IMessageInbox
{
    public Task SendAsync(Message message) => Task.Run(() => database.AddMessage(message));
}

using System.Data;
using Domain;
using Npgsql;

namespace Infrastructure;

public class TrainerService : ITrainer
{


    public DbConnection _dbConnection;

    public TrainerService()
    {
        string connString = "Host=localhost;Port=5432;Database=gym_db;Username=postgres;Password=shamina1234";
        _dbConnection = new DbConnection(connString);
    }
    public void AddTrainer(Trainer trainer)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = @"Insert into trainers (name,age)
        values(@name,@age)";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("name", trainer.Name);
        cmd.Parameters.AddWithValue("age", trainer.Age);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine("Added!");
    }

    public void DeleteTrainerById(int id)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();
        string delete = "Delete from trainers where id=@id";
        using var cmd = new NpgsqlCommand(delete, conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine("Deleted succesfully!");
    }

    public void ShowAllTrainers()
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();
        string query = "select * from trainers";
        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, conn);
        NpgsqlCommandBuilder builder = new NpgsqlCommandBuilder(adapter);
        DataSet ds = new DataSet();
        adapter.Fill(ds);

        DataTable table = ds.Tables[0];
        System.Console.WriteLine(table.TableName);

        foreach (DataColumn item in table.Columns)
        {
            System.Console.Write($"{item}\t");
        }
        System.Console.WriteLine();
        System.Console.WriteLine("***********************");

        foreach (DataRow item in table.Rows)
        {
            var cells = item.ItemArray;
            foreach (var cell in cells)
            {
                System.Console.Write($"{cell}\t");
            }
            System.Console.WriteLine();

        }
    }

    public void UpdateTrainerByAge(int newAge, int id)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();
        string update = "Update trainers set age=@age where id=@id";
        using var cmd = new NpgsqlCommand(update, conn);
        cmd.Parameters.AddWithValue("age", newAge);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine("Updated!!!");
    }
}

using System.Data;
using Npgsql;

public class MemberService : IMember
{

    public DbConnection _dbConnetion;

    public MemberService()
    {
        string connString = "Host=localhost;Port=5432;Database=gym_db;Username=postgres;Password=shamina1234";
        _dbConnetion = new DbConnection(connString);
    }
    public void AddMember(Member member)
    {
        using var conn = _dbConnetion.GetConnection();
        conn.Open();

        string query = @"insert into members (fullname,age,selectedSport)
        values(@name,@age,@selectedS)";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("name", member.FullName);
        cmd.Parameters.AddWithValue("age", member.Age);
        cmd.Parameters.AddWithValue("selectedS", member.SelectedSport);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine("Added!!!");

    }

    public void DeleteMember(int id)
    {
        using var conn = _dbConnetion.GetConnection();
        conn.Open();
        string query = "delete from members where id=@id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine("Deleted");
    }

    public void ShowAllMembers()
    {
        using var conn = _dbConnetion.GetConnection();
        conn.Open();
        string query = "select * from members";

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
        System.Console.WriteLine("********************");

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

    public void UpdateMember(int age, int id)
    {
        using var conn = _dbConnetion.GetConnection();
        conn.Open();
        string query = "update members set age=@age where id=@id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("age", age);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        System.Console.WriteLine("Updated!!!");
    }
}
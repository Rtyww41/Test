using System;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class ResultRepository
{
    private MySqlConnection connection;

    public ResultRepository(IOptions<DatabaseConnection> option)
    {
        connection = new MySqlConnection(option.Value.ConnectionString);
    }

    public void InsertResult(Result result)
    {
        string sql = "insert into Results values (0, @userid, @testid, @score, @maxscore)";
        try
        {
            connection.Open();
            using (var mc = new MySqlCommand(sql, connection))
            {
                mc.Parameters.AddWithValue("userid", result.UserId);
                mc.Parameters.AddWithValue("testid", result.TestId);
                mc.Parameters.AddWithValue("score", result.Score);
                mc.Parameters.AddWithValue("maxscore", result.MaxScore);
                mc.ExecuteNonQuery();
            }

            connection.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}
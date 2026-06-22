using System;
using System.Collections.Generic;
using System.Data;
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

    public List<Result> GetAllResults()
    {
        List<Result> results = new();
        string sql = @"select * from results";
        try
        {
            connection.Open();
            using var cmd = new MySqlCommand(sql, connection);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                results.Add(new Result()
                {
                    UserId = dr.GetInt32("user_id"),
                    TestId = dr.GetInt32("test_id"),
                    Score = dr.GetInt32("score"),
                    MaxScore = dr.GetInt32("max_score")
                });
            }
        }
        finally
        {
            connection.Close();
        }
        return results;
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
        finally
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }
    }
}
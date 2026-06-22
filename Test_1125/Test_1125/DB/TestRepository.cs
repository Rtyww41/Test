using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class TestRepository
{
    private readonly string _connectionString;
    public TestRepository(IOptions<DatabaseConnection> connection)
    {
        _connectionString = connection.Value.ConnectionString;
    }
    
    public List<Test> GetAll()
    {
        var list = new List<Test>();
        string sql = "SELECT id, title, description FROM tests";
        try
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Test
                {
                    Id = reader.GetInt32("id"),
                    Title = reader.GetString("title"),
                    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description")
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        return list;
    }
    
    public int Add(Test test)
    {
        string sql = "INSERT INTO tests (title, description) VALUES (@title, @description); SELECT LAST_INSERT_ID();";
        try
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@title", test.Title);
            cmd.Parameters.AddWithValue("@description", test.Description);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return 0;
        }
    }
}

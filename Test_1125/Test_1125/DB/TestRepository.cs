using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class TestRepository
{
    private MySqlConnection connection;

    public TestRepository(IOptions<DatabaseConnection> conString)
    {
        connection = new MySqlConnection(conString.Value.ConnectionString);
    }

    public List<Test> GetAll()
    {
        List<Test> test = new List<Test>();
        try
        {
            connection.Open();
            string sql = "select * from Tests;";
            using (var mc = new MySqlCommand(sql, connection))
            using (var dr = mc.ExecuteReader())
            {
                while (dr.Read())
                {
                    test.Add(new Test
                    {
                        Id = dr.GetInt32("id"),
                        Title = dr.GetString("title"),
                        AuthorId =  dr.GetInt32("author_id")
                    });
                }
            }
        }
        catch (MySqlException ex)
        {
            Console.WriteLine(ex);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        finally
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }
        return test;
    }
}

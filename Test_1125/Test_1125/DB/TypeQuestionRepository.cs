using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;
using Tmds.DBus.Protocol;

namespace Test_1125.DB;

public class TypeQuestionRepository
{
    private MySqlConnection connection;

    public TypeQuestionRepository(IOptions<DatabaseConnection> conString)
    {
        connection = new MySqlConnection(conString.Value.ConnectionString);
    }

    public List<TypeQuestion> GetAll()
    {
        List<TypeQuestion> types = new List<TypeQuestion>();
        try
        {
            connection.Open();
            string sql = "select * from TypeQuestion";
            using (var mc = new MySqlCommand(sql, connection))
            using (var dr = mc.ExecuteReader())
            {
                while (dr.Read())
                {
                    types.Add(new TypeQuestion
                    {
                        Id = dr.GetInt32("id"),
                        Title = dr.GetString("title")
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
        return types;
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class RoleRepository
{
    private MySqlConnection connection;
    public RoleRepository(IOptions<DatabaseConnection> conString)
    {
        connection = new MySqlConnection(conString.Value.ConnectionString);
    }

    public List<Role> GetRoles()
    {
        List<Role> roles = new List<Role>();
        try
        {
            connection.Open();
            string sql = "select id, title from roles";
            using (var mc = new MySqlCommand(sql, connection))
            using (var dr = mc.ExecuteReader())
            {
                while (dr.Read())
                {
                    roles.Add(new Role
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
        return roles;
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class UserRepository
{
    private readonly MySqlConnection _connection;
    public UserRepository(IOptions<DatabaseConnection> conString)
    {
        _connection = new MySqlConnection(conString.Value.ConnectionString);
    }

    public User GetByUsername(string username)
    {
        User user = null;
        try
        {
            _connection.Open();
            string sql = "select id, username, password_hash, role_id from users where username = @username";
            using (var cmd = new MySqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("@username", username);
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        user = new User
                        {
                            Id = dr.GetInt32("id"),
                            Username = dr.GetString("username"),
                            PasswordHash = dr.GetString("password_hash"),
                            RoleId = dr.GetInt32("role_id")
                        };
                    }
                }
            }
        }
        catch (MySqlException ex)
        {
            Console.WriteLine(ex);
        }
        finally
        {
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
        return user;
    }

    public List<User> GetAll()
    {
        List<User> users = new List<User>();
        try
        {
            _connection.Open();
            string sql = "select * from users";
            using (var mc = new MySqlCommand(sql, _connection))
            using (var dr = mc.ExecuteReader())
            {
                while (dr.Read())
                {
                    users.Add(new User
                    {
                        Id = dr.GetInt32("id"),
                        Username = dr.GetString("username"),
                        PasswordHash = dr.GetString("password_hash"),
                        RoleId = dr.GetInt32("role_id"),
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
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
        return users;
    }
    
    public int Insert(User user)
    {
        try
        {
            _connection.Open();
            string sql =
                @"insert into users (username, password_hash, role_id) values (@username, @passwordHash, @roleId);";
            using (var mc = new MySqlCommand(sql, _connection))
            {
                mc.Parameters.AddWithValue("@username", user.Username);
                mc.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
                mc.Parameters.AddWithValue("@roleId", user.RoleId);
                int rows = mc.ExecuteNonQuery();
                if (rows > 0)
                    return (int)mc.LastInsertedId;
                return 0;
            }
        }
        finally
        {
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
    }
    
    public bool Exists(string username)
    {
        try
        {
            _connection.Open();
            string sql = @"select count(*) from users where username = @username";
            using (var mc = new MySqlCommand(sql, _connection))
            {
                mc.Parameters.AddWithValue("@username", username.Trim());
                return Convert.ToInt32(mc.ExecuteScalar()) > 0;
            }
        }
        finally
        {
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
    }
    
    public User Authenticate(string username, string password)
    {
        User user = null;
        try
        {
            _connection.Open();
            string hasedPassword = HashHelper.HashPassword(password);
            string sql = @"select * from users where username = @username and password_hash = @passwordHash";
            using (var mc = new MySqlCommand(sql, _connection))
            {
                mc.Parameters.AddWithValue("@username", username.Trim());
                mc.Parameters.AddWithValue("@passwordHash", hasedPassword);
                using (var dr = mc.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        user = new User
                        {
                            Id = dr.GetInt32("id"),
                            Username = dr.GetString("username"),
                            PasswordHash = dr.GetString("password_hash"),
                            RoleId = dr.GetInt32("role_id")
                        };
                    }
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
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
        return user;
    }
}
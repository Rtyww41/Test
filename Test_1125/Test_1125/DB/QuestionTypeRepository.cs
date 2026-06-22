using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;
using Tmds.DBus.Protocol;

namespace Test_1125.DB;

public class QuestionTypeRepository
{
    private readonly MySqlConnection _connection;
    public QuestionTypeRepository(IOptions<DatabaseConnection> conString)
    {
        _connection = new MySqlConnection(conString.Value.ConnectionString);
    }

    public List<QuestionType> GetAll()
    {
        var types = new List<QuestionType>();
        try
        {
            _connection.Open();
            string sql = "select * from TypeQuestion order by id;";
            using (var cmd = new MySqlCommand(sql, _connection))
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    types.Add(new QuestionType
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
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
        return types;
    }

    public int Insert(QuestionType question)
    {
        try
        {
            _connection.Open();
            string sql = "insert into QuestionTypes (id, title) values (@id, @title);";
            using var cmd = new MySqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@title", question.Title);
            return (int)cmd.ExecuteScalar();
        }
        finally
        { 
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
    }

    public bool Update(QuestionType type)
    {
        try
        {
            _connection.Open();
            string sql = "update QuestionTypes set title = @title where id = @id;";
            using var cmd = new MySqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@title", type.Title);
            cmd.Parameters.AddWithValue("@id", type.Id);
            return true;
        }
        finally{
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
    }

    public bool Delete(int id)
    {
        try
        {
            _connection.Open();
            string sql = "delete from QuestionTypes where id = @id;";
            using var cmd = new MySqlCommand(sql, _connection);
            cmd.Parameters.AddWithValue("@id", id);
            return true;
        }
        finally
        {
            if (_connection.State == ConnectionState.Open)
                _connection.Close();
        }
    }
}
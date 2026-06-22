using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class QuestionRepository
{
    private readonly string _connectionString;
    public QuestionRepository(IOptions<DatabaseConnection> connect)
    {
        _connectionString = connect.Value.ConnectionString;
    }
    
    public List<Question> GetQuestionsByTest(Test test)
    {
        List<Question> result = new List<Question>();
        string sql = @"select q.*, t.Title from questions q join types t on q.type_id = t.id where test_id = @testId limit 15";
        try
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            using (var mc = new MySqlCommand(sql, connection))
            {
                mc.Parameters.AddWithValue("@testId", test.Id);
                using (var dr = mc.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        result.Add(new Question
                        {
                            Id = dr.GetInt32("id"),
                            TestId = dr.GetInt32("test_id"),
                            QuestionText = dr.GetString("question_text"),
                            TypeId = dr.GetInt32("type_id"),
                            QuestionType = new QuestionType()
                            {
                                Id = dr.GetInt32("type_id"),
                                Title = dr.GetString("title"),
                            }
                        });
                    }
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        return result;
    }
    
    public int Add(Question question)
    {
        string sql = @"insert into questions (test_id, question_text, type_id) values (@testId, @text, @typeId); select last_insert_id();";
        try
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@testId", question.TestId);
            cmd.Parameters.AddWithValue("@text", question.QuestionText);
            cmd.Parameters.AddWithValue("@typeId", question.QuestionType != null ? question.QuestionType.Id : question.TypeId);
            
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return 0;
        }
    }
}
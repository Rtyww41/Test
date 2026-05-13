using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class AnswerRepository
{
    MySqlConnection connection;

    public AnswerRepository(IOptions<DatabaseConnection> connect)
    {
        connection = new MySqlConnection(connect.Value.ConnectionString);
    }

    public List<Answer> GetAnswersByTest(Question question)
    {
        List<Answer> result = new List<Answer>();
        string sql = "select * from Answers where question_id = " + question.Id;
        try
        {
            connection.Open();
            using (var mc = new MySqlCommand(sql, connection))
            using (var dr = mc.ExecuteReader())
            {
                while (dr.Read())
                {
                    result.Add(new Answer
                    {
                        Id = dr.GetInt32("id"),
                        QuestionId = dr.GetInt32("question_id"),
                        Text = dr.GetString("text"),
                        IsCorrect = dr.GetBoolean("is_correct"),
                        Points = dr.GetInt32("points")
                    });
                }
            }

            connection.Close();
        }
        catch (MySqlException ex)
        {
            Console.WriteLine(ex);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        return result;
    }
}
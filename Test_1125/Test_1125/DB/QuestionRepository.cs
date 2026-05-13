using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class QuestionRepository
{
    private MySqlConnection connection;

    public QuestionRepository(IOptions<DatabaseConnection> connect)
    {
        connection = new MySqlConnection(connect.Value.ConnectionString);
    }

    public List<Question> GetQuestionsByTest(Test test)
    {
        List<Question> result = new List<Question>();
        string sql = "select * from Questions where test_id = " + test.Id;
        try
        {
            connection.Open();
            using (var mc = new MySqlCommand(sql, connection))
            using (var dr = mc.ExecuteReader())
            {
                while (dr.Read())
                {
                    result.Add(new Question
                    {
                        Id = dr.GetInt32("id"),
                        TestId = dr.GetInt32("test_id"),
                        QuestionText = dr.GetString("question_text"),
                    });
                }
            }

            connection.Close();
        }
        catch (MySqlException ex)
        {
            Console.WriteLine(ex);
        }
        catch  (Exception e)
        {
            Console.WriteLine(e);
        }
        return result;
    }
}
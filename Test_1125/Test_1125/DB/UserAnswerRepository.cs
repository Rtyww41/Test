using System;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class UserAnswerRepository
{
    private MySqlConnection connection;

    public UserAnswerRepository(IOptions<DatabaseConnection> option)
    {
        connection = new MySqlConnection(option.Value.ConnectionString);
    }

    public void InsertUserAnswer(UserAnswer userAnswer)
    {
        string sql = "insert into UserAnswers values (0, @resultid, @questionid, @selectedanswerid, @openanswertext)";
        try
        {
            connection.Open();
            using (var mc = new MySqlCommand(sql, connection))
            {
                mc.Parameters.AddWithValue("resultid", userAnswer.ResultId);
                mc.Parameters.AddWithValue("questionid", userAnswer.QuestionId);
                mc.Parameters.AddWithValue("selectedanswerid", userAnswer.SelectedAnswerId);
                mc.Parameters.AddWithValue("openanswertext", userAnswer.OpenAnswerText);
                mc.ExecuteNonQuery();
            }

            connection.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
       
    }
}
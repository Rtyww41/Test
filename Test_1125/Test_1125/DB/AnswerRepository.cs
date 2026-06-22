using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Test_1125.Models;

namespace Test_1125.DB;

public class AnswerRepository
{
     private readonly string _connectionString;
    public AnswerRepository(IOptions<DatabaseConnection> connection)
    {
        _connectionString = connection.Value.ConnectionString;
    }
    
    public int Add(Answer answer)
    {
        string sql = "INSERT INTO answers (question_id, text, is_correct, points) VALUES (@q_id, @text, @is_correct, @points); SELECT LAST_INSERT_ID();";
        try
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@q_id", answer.QuestionId);
            cmd.Parameters.AddWithValue("@text", answer.Text);
            cmd.Parameters.AddWithValue("@is_correct", answer.IsCorrect ? 1 : 0);
            cmd.Parameters.AddWithValue("@points", answer.Points);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return 0;
        }
    }
    
    public List<Answer> GetAnswersByQuestionId(int questionId)
    {
        var list = new List<Answer>();
        string sql = "SELECT id, question_id, text, is_correct, points FROM answers WHERE question_id = @q_id";
        try
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@q_id", questionId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Answer
                {
                    Id = reader.GetInt32("id"),
                    QuestionId = reader.GetInt32("question_id"),
                    Text = reader.GetString("text"),
                    IsCorrect = reader.GetBoolean("is_correct"),
                    Points = reader.GetInt32("points")
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        return list;
    }
}

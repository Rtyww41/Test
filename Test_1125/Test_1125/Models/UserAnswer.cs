using System.Collections.Generic;

namespace Test_1125.Models;

public class UserAnswer
{
    public int Id { get; set; }
    public int ResultId { get; set; }
    public int QuestionId { get; set; }
    public int SelectedAnswerId { get; set; }
    public string OpenAnswerText { get; set; }
}
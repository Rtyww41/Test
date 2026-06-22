using System;
using System.Collections.Generic;

namespace Test_1125.Models;

public class Question
{
    public int Id { get; set; }
    public int TestId { get; set; }
    public string QuestionText { get; set; }
    public int TypeId { get; set; }
    public QuestionType QuestionType { get; set; }
}
using CommunityToolkit.Mvvm.ComponentModel;

namespace Test_1125.Models;

public partial class Answer : ObservableObject
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string Text  { get; set; }
    public bool IsCorrect { get; set; }
    public int Points { get; set; }
    [ObservableProperty] private bool _isSelected;
}
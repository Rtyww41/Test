using CommunityToolkit.Mvvm.ComponentModel;
using Test_1125.Models;

namespace Test_1125.ViewModels;

public partial class UserAnswerWindowViewModel : ViewModelBase
{
    [ObservableProperty] UserAnswer _userAnswer;
    [ObservableProperty] private string _answerText;

    public UserAnswerWindowViewModel(UserAnswer userAnswer, string answerText)
    {
        UserAnswer = userAnswer;
        AnswerText = answerText;
    }
}
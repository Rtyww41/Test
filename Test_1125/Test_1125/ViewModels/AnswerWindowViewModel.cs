using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Test_1125.DB;
using Test_1125.Models;

namespace Test_1125.ViewModels;

public partial class AnswerWindowViewModel : ViewModelBase
{
    private readonly AnswerRepository _answerRepository;
    private readonly Answer _answer;
    private Action close;
    [ObservableProperty] private string _questionText;
    [ObservableProperty] private string _answerText;
    [ObservableProperty] private bool _isCorrect;
    [ObservableProperty] private bool _points;
    [ObservableProperty] Answer _selectedAnswer;
    [ObservableProperty] private bool _allAnswerDone;

    Dictionary<Question, char?> answers = new();

    private void CheckAnswersDone()
    {
        AllAnswerDone = !answers.ContainsValue(null);
    }

    public AnswerWindowViewModel(AnswerRepository answerRepository, Answer answer)
    {
        _answerRepository = answerRepository;
        _answer = answer;
    }
    
    [RelayCommand]
    private void Close()
    {
        close();
    }
    
    public void SetClose(Action close)
    {
        this.close = close;
    } 
}
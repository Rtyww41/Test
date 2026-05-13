using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Test_1125.DB;
using Test_1125.Models;

namespace Test_1125.ViewModels;

public partial class TestWindowViewModel : ViewModelBase
{
    private readonly ResultRepository _resultRepository;
    private readonly Test _tests;
    [ObservableProperty] private string _username;
    [ObservableProperty] List<Question> _questions;
    [ObservableProperty] private string _title;
    [ObservableProperty] private Question _selectedQuestion;

    private Dictionary<Question, char?> answers = new();
    
    [ObservableProperty] private string _answer;
    
}
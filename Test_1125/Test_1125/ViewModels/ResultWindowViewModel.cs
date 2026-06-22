using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Test_1125.Models;

namespace Test_1125.ViewModels;

public partial class ResultWindowViewModel : ViewModelBase
{
    [ObservableProperty] private Result? _result;
    [ObservableProperty] private string _title = string.Empty;
    
    public string ScoreText => Result != null ? $"{Result.Score:0} из {Result.MaxScore:0}" : "";
    public double Percentage => (Result != null && Result.MaxScore != 0) ? Math.Round(Result.Score * 100.0 / Result.MaxScore, 2) : 0;
    
    public ResultWindowViewModel() { }
    
    public void Initialize(Result result, string testTitle)
    {
        Result = result;
        Title = testTitle;
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using Test_1125.Models;

namespace Test_1125.ViewModels;

public partial class ResultWindowViewModel : ViewModelBase
{
    [ObservableProperty] Result _result;
    [ObservableProperty] private string _title;

    public ResultWindowViewModel(Result result, string testTitle)
    {
        Result = result;
        Title = testTitle;
    }
}
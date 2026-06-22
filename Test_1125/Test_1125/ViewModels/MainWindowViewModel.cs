using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Test_1125.DB;
using Test_1125.Models;
using Test_1125.Views;

namespace Test_1125.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _provider;
    private readonly TestRepository _testRepository;
    private readonly User _user;
    private Action _closeAction;
    [ObservableProperty] private string _username;
    [ObservableProperty] List<Test> _tests;
    [ObservableProperty] Test _selectedTest;
    
    public MainWindowViewModel(IServiceProvider provider, TestRepository testRepository,  User user)
    {
        _provider = provider;
        _testRepository = testRepository;
        _user = user;
        Tests = _testRepository.GetAll();
    }

    [RelayCommand]
    public void StartTests()
    {
        if (SelectedTest == null)
            return;
        
        var questionRepo = _provider.GetRequiredService<QuestionRepository>();
        var answerRepo = _provider.GetRequiredService<AnswerRepository>();
        var resultRepo = _provider.GetRequiredService<ResultRepository>();
        
        var vm = _provider.GetRequiredService<TestWindowViewModel>();
        vm.Initialize(SelectedTest, _user);
        var win = _provider.GetRequiredService<TestWindow>();
        win.DataContext = vm;
        win.Show();
        _closeAction?.Invoke();
    }

    public void SetClose(Action closeAction)
    {
        _closeAction = closeAction;
    }
}
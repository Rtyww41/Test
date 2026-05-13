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
    [ObservableProperty] private string username;
    [ObservableProperty] List<Test> tests;
    [ObservableProperty] Test selectedTests;

    public MainWindowViewModel(IServiceProvider provider, TestRepository repository)
    {
        _provider = provider;
        Tests = repository.GetAll();
    }

    [RelayCommand]
    public void StartTests()
    {
        if (SelectedTests == null)
            return;
        var vm = ActivatorUtilities.CreateInstance<TestWindowViewModel>(_provider, SelectedTests);
        vm.Username = username;
        var win = _provider.GetRequiredService<TestWindow>();
        win.DataContext = vm;
        win.Show();
    }
    
}
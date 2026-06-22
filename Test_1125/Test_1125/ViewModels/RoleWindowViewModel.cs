using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Test_1125.DB;
using Test_1125.Models;
using Test_1125.Views;

namespace Test_1125.ViewModels;

public partial class RoleWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _provider;
    private Action _closeAction;
     
    public RoleWindowViewModel(IServiceProvider provider)
    {
        _provider = provider;
    }

    [RelayCommand]
    private void OpenQuestions()
    {
        var win = _provider.GetRequiredService<TeacherWindow>();
        var vm = _provider.GetRequiredService<TeacherWindowViewModel>();
        win.DataContext = vm;
        win.Show();
        _closeAction?.Invoke();
    }
    
    [RelayCommand]
    private  void OpenResults()
    {
        var win = _provider.GetRequiredService<ResultWindow>();
        var vm = _provider.GetRequiredService<ResultWindowViewModel>();
        win.DataContext = vm;
        win.Show();
        _closeAction?.Invoke();
    }
    
    [RelayCommand]
    private void Exit()
    {
        Environment.Exit(0);
    }
    
    public void SetClose(Action closeAction)
    {
        _closeAction = closeAction;
    }
}
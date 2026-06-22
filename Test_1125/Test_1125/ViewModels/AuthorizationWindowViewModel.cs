using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using Test_1125.DB;
using Test_1125.Models;
using Test_1125.Views;

namespace Test_1125.ViewModels;

public partial class AuthorizationWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _provider;
    private readonly UserRepository _userRepository;
    [ObservableProperty] private string _login;
    [ObservableProperty] private string _password;
    [ObservableProperty] private string _errorMessage;
    [ObservableProperty] private bool _isLoading;
    private Action _closeAction;

    public AuthorizationWindowViewModel(IServiceProvider provider, UserRepository userRepository)
    {
        _provider = provider;
        _userRepository = userRepository;
    }

    [RelayCommand]
    private void Authorize()
    {
        if (IsLoading)
            return;
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Login))
            {
                ErrorMessage = "Введите логин";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите пароль";
                return;
            }

            User user = _userRepository.Authenticate(Login, Password);

            if (user == null)
            {
                ErrorMessage = "Неверный логин или пароль";
                return;
            }

            OpenMainWindow(user);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void GoToRegistration()
    {
        var vm = ActivatorUtilities.CreateInstance<RegistrationWindowViewModel>(_provider);
        var win = _provider.GetRequiredService<RegistrationWindow>();
        win.DataContext = vm;
        win.Show();
        _closeAction?.Invoke();
    }

    private void OpenMainWindow(User user)
    {
        switch (user.RoleId)
        {
            case 1:
            {
                var vm = ActivatorUtilities.CreateInstance<MainWindowViewModel>(_provider, user);
                vm.Username = user.Username;
                
                var win = _provider.GetRequiredService<MainWindow>();
                win.DataContext = vm;
                vm.SetClose(win.Close);
                win.Show();
                _closeAction?.Invoke();
                break;
            }

            case 2:
            {
                var roleWin = _provider.GetRequiredService<RoleWindow>();
                var roleVm = _provider.GetRequiredService<RoleWindowViewModel>();
                roleWin.DataContext = roleVm;
                roleWin.Show();
                _closeAction?.Invoke();
                break;
            }
        }
    }

    public void SetClose(Action closeAction)
    {
        _closeAction = closeAction;
    }
}
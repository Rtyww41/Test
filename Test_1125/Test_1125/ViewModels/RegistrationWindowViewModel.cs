using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Test_1125.DB;
using Test_1125.Models;
using Test_1125.Views;

namespace Test_1125.ViewModels;

public partial class RegistrationWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _provider;
    private readonly UserRepository _userRepository;
    private readonly RoleRepository _roleRepository;
    [ObservableProperty] private string _login;
    [ObservableProperty] private string _password;
    [ObservableProperty] private string _confirmPassword;
    [ObservableProperty] private string _errorMessage;
    [ObservableProperty] private string _successMessage;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private List<Role> _roles;
    [ObservableProperty] private Role _selectedRole;

    public RegistrationWindowViewModel(IServiceProvider provider, UserRepository
        userRepository, RoleRepository roleRepository)
    {
        _provider = provider;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        LoadRoles();
    }

    private void LoadRoles()
    {
        try
        {
            Roles = _roleRepository.GetRoles();
            if (Roles != null && Roles.Any())
            {
                SelectedRole = Roles.FirstOrDefault(r => r.Title == "Студент") ?? Roles.First();
            }
        }
        catch
        {
            ErrorMessage = "Ошибка загрузки ролей";
        }
    }

    [RelayCommand]
    private void Register()
    {
        if (IsLoading)
            return;
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(Login))
            {
                ErrorMessage = "Введите логин";
                return;
            }

            Login = Login.Trim();
            
            if (Login.Length < 3)
            {
                ErrorMessage = "Логин должен содержать минимум 3 символа";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите пароль";
                return;
            }

            if (Password.Length < 4)
            {
                ErrorMessage = "Пароль должен содержать минимум 4 символа";
                return;
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Пароли не совпадают";
                return;
            }

            
            Login = Login.Trim();
            if (_userRepository.Exists(Login))
            {
                ErrorMessage = "Пользователь уже существует";
                return;
            }

            if (SelectedRole == null)
            {
                ErrorMessage = "Выберите роль";
                return;
            }

            var newUser = new User
            {
                Username = Login,
                PasswordHash = HashHelper.HashPassword(Password),
                RoleId = SelectedRole.Id
            };
            
            int userId = _userRepository.Insert(newUser);
            if (userId > 0)
            {
                SuccessMessage = "Регистрация успешна!";
                GoToAuthorization();
            }
            else
            {
                ErrorMessage = "Не удалось поменять пользователя";
            }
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
    private void GoToAuthorization()
    {
        var vm = ActivatorUtilities.CreateInstance<AuthorizationWindowViewModel>(
            _provider, _provider.GetRequiredService<UserRepository>());
        var win = _provider.GetRequiredService<AuthorizationWindow>();
        win.DataContext = vm;
        win.Show();
    }
}
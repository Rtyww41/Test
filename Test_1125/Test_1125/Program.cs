using Avalonia;
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Test_1125.DB;
using Test_1125.ViewModels;
using Test_1125.Views;

namespace Test_1125;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder().
            ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json")
                    .AddEnvironmentVariables();
            }).
            ConfigureServices((c, s) =>
            {
                s.Configure<DatabaseConnection>(c.Configuration.GetSection("DatabaseConnection"));
                s.AddTransient<MainWindow>();
                s.AddTransient<MainWindowViewModel>();
                s.AddTransient<TestRepository>();
                s.AddTransient<TestWindowViewModel>();
                s.AddTransient<TestWindow>();
                s.AddTransient<QuestionRepository>();
                s.AddTransient<ResultRepository>();
                s.AddTransient<ResultWindowViewModel>();
                s.AddTransient<ResultWindow>();
                s.AddTransient<UserRepository>();
                s.AddTransient<AuthorizationWindowViewModel>();
                s.AddTransient<AuthorizationWindow>();
                s.AddTransient<RegistrationWindowViewModel>();
                s.AddTransient<RegistrationWindow>();
                s.AddTransient<UserAnswerRepository>();
                s.AddTransient<AnswerRepository>();
                s.AddTransient<RoleRepository>();
                s.AddTransient<RoleWindowViewModel>();
                s.AddTransient<RoleWindow>();
                s.AddTransient<QuestionTypeRepository>();
                s.AddTransient<TeacherWindowViewModel>();
                s.AddTransient<TeacherWindow>();
            }).
            Build();
        BuildAvaloniaApp(host.Services)
            .StartWithClassicDesktopLifetime(args);
    }
        

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp(IServiceProvider serviceProvider)
        => AppBuilder.Configure(() => new App(serviceProvider))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Test_1125.Views;

public partial class RoleWindow : Window
{
    public RoleWindow()
    {
        InitializeComponent();
    }
    
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is ViewModels.RoleWindowViewModel vm)
        {
            vm.SetClose(this.Close);
        }
    }
}
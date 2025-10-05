using Avalonia.Controls;
using Avalonia.Input;
using EaziCalc.ViewModels;

namespace EaziCalc.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        KeyDown += OnKeyDown;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm) return;

        // Handle numpad digits
        if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
        {
            var digit = ((int)e.Key - (int)Key.NumPad0).ToString();
            vm.InputCommand.Execute(digit);
            return;
        }

        switch (e.Key)
        {
            case Key.Decimal:
                vm.InputCommand.Execute(".");
                break;
            case Key.Add:
                vm.OpCommand.Execute("+");
                break;
            case Key.Subtract:
                vm.OpCommand.Execute("-");
                break;
            case Key.Multiply:
                vm.OpCommand.Execute("×");
                break;
            case Key.Divide:
                vm.OpCommand.Execute("÷");
                break;
            case Key.Enter:
                vm.EqualsCommand.Execute(null!);
                break;
            case Key.Back:
                vm.BackspaceCommand.Execute(null!);
                break;
            case Key.Escape:
                vm.ClearCommand.Execute(null!);
                break;
        }
    }
}

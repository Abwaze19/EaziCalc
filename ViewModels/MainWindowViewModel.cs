using System;
using System.Globalization;
using EaziCalc.Models;

namespace EaziCalc.ViewModels;

// Minimal, beginner-friendly calculator ViewModel
public partial class MainWindowViewModel : ViewModelBase
{
    // Operator symbols kept as constants for clarity and reuse
    private const string AddOp = "+";
    private const string SubOp = "-";
    private const string MulOp = "×";
    private const string DivOp = "÷";
    // What the user sees on the calculator screen
    private string display = "0";
    // First value entered before an operator is chosen
    private double? leftValue;
    // The operator chosen ("+", "-", "×", "÷")
    private string? operatorSymbol;

    public string Display
    {
        get { return display; }
        set
        {
            if (display == value) return;
            display = value;
            OnPropertyChanged();
        }
    }

    public DelegateCommand InputCommand { get; private set; }
    public DelegateCommand ClearCommand { get; private set; }
    public DelegateCommand OpCommand { get; private set; }
    public DelegateCommand EqualsCommand { get; private set; }
    public DelegateCommand BackspaceCommand { get; private set; }
    public DelegateCommand SignCommand { get; private set; }
    public DelegateCommand PercentCommand { get; private set; }

    public MainWindowViewModel()
    {
        ClearAll();

        InputCommand = new DelegateCommand(parameter =>
        {
            var value = Convert.ToString(parameter, CultureInfo.InvariantCulture) ?? string.Empty;
            AppendInput(value);
        });

        ClearCommand = new DelegateCommand(() => ClearAll());

        OpCommand = new DelegateCommand(parameter =>
        {
            var nextOp = Convert.ToString(parameter, CultureInfo.InvariantCulture) ?? string.Empty;
            if (nextOp is not (AddOp or SubOp or MulOp or DivOp)) return;

            double current = ParseOrZero(Display);
            if (leftValue is null)
            {
                leftValue = current;
            }
            else if (operatorSymbol != null)
            {
                leftValue = ApplyOperator(leftValue.Value, current, operatorSymbol);
                Display = leftValue.Value.ToString(CultureInfo.InvariantCulture);
            }

            operatorSymbol = nextOp;
            Display = "0";
        });

        EqualsCommand = new DelegateCommand(() =>
        {
            if (leftValue is null || operatorSymbol == null) return;
            var right = ParseOrZero(Display);
            var result = ApplyOperator(leftValue.Value, right, operatorSymbol);
            Display = result.ToString(CultureInfo.InvariantCulture);
            leftValue = null;
            operatorSymbol = null;
        });

        BackspaceCommand = new DelegateCommand(() =>
        {
            if (string.IsNullOrEmpty(Display)) { Display = "0"; return; }
            Display = Display.Length > 1 ? Display[..^1] : "0";
        });

        SignCommand = new DelegateCommand(() =>
        {
            if (string.IsNullOrEmpty(Display) || Display == "0") return;
            Display = Display.StartsWith("-") ? Display[1..] : "-" + Display;
        });

        PercentCommand = new DelegateCommand(() =>
        {
            if (string.IsNullOrEmpty(Display)) return;
            var v = ParseOrZero(Display) / 100.0;
            Display = v.ToString(CultureInfo.InvariantCulture);
        });
    }

    private void ClearAll()
    {
        Display = "0";
        leftValue = null;
        operatorSymbol = null;
    }

    private static bool TryRead(string text, out double value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = 0;
            return true;
        }
        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private static double ParseOrZero(string text)
    {
        TryRead(text, out var v);
        return v;
    }

    private static double ApplyOperator(double left, double right, string operatorSymbol)
    {
        return operatorSymbol switch
        {
            AddOp => left + right,
            SubOp => left - right,
            MulOp => left * right,
            DivOp => right == 0 ? double.NaN : left / right,
            _ => right
        };
    }

    private void AppendInput(string value)
    {
        if (value == ".")
        {
            if (string.IsNullOrEmpty(Display))
            {
                Display = "0.";
                return;
            }
            if (Display.Contains('.')) return;
        }
        if (Display == "0" && value != ".") Display = value; else Display += value;
    }
}

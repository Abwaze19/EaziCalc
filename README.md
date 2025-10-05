# EaziCalc

This basic, user-friendly desktop calculator runs on Avalonia UI (.NET 9).

![EaziCalc Screenshot](Assets/Eazicalc.jpeg)

## Features
- Simple operations: +, -, ×, ÷ % ± backspace clear
- Adaptable keypad and screen
- Keyboard compatibility (numpad): numbers, + - × ÷ decimal Enter, Backspace, Escape

## How to Start

### You'll Need
- .NET SDK 9.0 or later: https://dotnet.microsoft.com/download

### To Run
```bash
# from the project root
dotnet run
```

### To Build
```bash
dotnet build
```

```

## Keyboard Shortcuts
- Numbers: NumPad 0–9
- Decimal: NumPad .
- Math symbols: NumPad +, -, *, /
- Equals: Enter
- Backspace: Backspace
- Clear: Escape

## How It's Organized
- `Views/` UI XAML and code-behind
- `ViewModels/` basic calculator logic
- `Models/` `DelegateCommand` helper

## License
MIT. Check out `LICENSE`.

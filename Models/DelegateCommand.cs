using System;
using System.Windows.Input;

namespace EaziCalc.Models
{
	public sealed class DelegateCommand : ICommand
	{
		private readonly Action<object> execute;
		private readonly Func<object, bool> canExecute;

		public DelegateCommand(Action execute)
			: this(_ => execute(), _ => true)
		{
		}

		public DelegateCommand(Action<object> execute)
			: this(execute, _ => true)
		{
		}

		public DelegateCommand(Action<object> execute, Func<object, bool> canExecute)
		{
			this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
			this.canExecute = canExecute ?? (_ => true);
		}

		public event EventHandler? CanExecuteChanged;

		public bool CanExecute(object? parameter) => canExecute(parameter!);

		public void Execute(object? parameter) => execute(parameter!);

		public void RaiseCanExecuteChanged()
		{
			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
	}
}

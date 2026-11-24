using System.ComponentModel;
using System.Windows.Input;

namespace Mauimazing.AppIcon.Sample;

public sealed class IconChoice(string? name, ICommand useCommand) : INotifyPropertyChanged
{
	private bool _isCurrent;

	public event PropertyChangedEventHandler? PropertyChanged;

	public string? Name { get; } = name;

	public string Title { get; } = name ?? "Primary icon";

	public ICommand UseCommand { get; } = useCommand;

	public bool IsCurrent
	{
		get => _isCurrent;
		set
		{
			if (_isCurrent == value)
			{
				return;
			}

			_isCurrent = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCurrent)));
		}
	}
}

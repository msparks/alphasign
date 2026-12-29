using Microsoft.UI.Xaml;

namespace NogginSign.ExampleWinUI;

/// <summary>
/// Starts the app and opens its window
/// </summary>
public partial class App : Application
{
	private Window _window;

	public App()
	{
		InitializeComponent();
	}

	protected override void OnLaunched(LaunchActivatedEventArgs args)
	{
		_window = new MainWindow();
		_window.Activate();
	}
}

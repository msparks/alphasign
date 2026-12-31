using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using System;
using System.Linq;

namespace NogginSign.ExampleWinUI;

/// <summary>
/// A line of the sign that can be typed on.
/// It shows roughly what the sign will look like, apart from the mode and position.
/// </summary>
public sealed partial class SignLine : UserControl
{
	/// <summary>
	/// Marks where the value goes in the text
	/// </summary>
	public const string ValuePlaceholder = "{}";

	private SignColor _color = SignColor.None;

	private string _value = "";

	private int _maxPreviewLines;

	public SignLine()
	{
		InitializeComponent();
		MessageText.TextChanged += (sender, e) =>
		{
			UpdatePreview();
			TextChanged?.Invoke(this, EventArgs.Empty);
		};
		MessageText.GotFocus += (sender, e) => OnFocusChanged(true);
		MessageText.LostFocus += (sender, e) => OnFocusChanged(false);
	}

	public event EventHandler TextChanged;

	public event EventHandler IsEditingChanged;

	public bool IsEditing { get; private set; }

	public string Text
	{
		get => MessageText.Text;
		set => MessageText.Text = value;
	}

	public SignColor Color
	{
		get => _color;
		set
		{
			_color = value ?? SignColor.None;
			// The names of the colours are sent instead of the text
			MessageText.IsEnabled = _color != SignColor.All;
			UpdatePreview();
		}
	}

	/// <summary>
	/// What to show in place of <see cref="ValuePlaceholder"/>
	/// </summary>
	public string Value
	{
		get => _value;
		set
		{
			_value = value;
			UpdatePreview();
		}
	}

	/// <summary>
	/// Will a value be sent as part of this line
	/// </summary>
	public bool HasValue => _color != SignColor.All && Text.Contains(ValuePlaceholder);

	/// <summary>
	/// Sets how this line is described and how much of the sign it has
	/// </summary>
	public void SetUp(string name, string placeholder, int maxPreviewLines)
	{
		AutomationProperties.SetName(MessageText, name);
		MessageText.PlaceholderText = placeholder;
		_maxPreviewLines = maxPreviewLines;
		UpdatePreview();
	}

	/// <summary>
	/// The text to send, with its colour codes. This is empty if there is nothing to show.
	/// </summary>
	public string ToSignText()
	{
		if (_color == SignColor.All)
		{
			return String.Join(" ", SignColor.Named.Select(c => c.Code + c.Name));
		}

		// Empty text clears the message, so don't add a colour code to it
		return String.IsNullOrWhiteSpace(Text) ? "" : _color.Code + Text;
	}

	private void OnFocusChanged(bool isEditing)
	{
		IsEditing = isEditing;
		UpdatePreview();
		IsEditingChanged?.Invoke(this, EventArgs.Empty);
	}

	/// <summary>
	/// The message box shows the text itself, unless it can't show what the sign will
	/// </summary>
	private void UpdatePreview()
	{
		// A text box can't draw gradients, so those are only shown when the message isn't being edited
		var isGradient = _color.Brush is GradientBrush;
		MessageText.Foreground = isGradient ? SignColor.None.Brush : _color.Brush;

		var isAllColors = _color == SignColor.All;
		var isPreviewShown = isAllColors || (!IsEditing && Text.Length > 0 && (isGradient || HasValue));
		Preview.Visibility = isPreviewShown ? Visibility.Visible : Visibility.Collapsed;
		// Keep the message box in place, so that it can still be clicked
		MessageText.Opacity = isPreviewShown ? 0 : 1;

		Preview.Inlines.Clear();
		if (isAllColors)
		{
			// The names are smaller, so another line of them fits
			Preview.FontSize = 20;
			Preview.MaxLines = _maxPreviewLines + 1;
			foreach (var namedColor in SignColor.Named)
			{
				Preview.Inlines.Add(new Run { Text = namedColor.Name + " ", Foreground = namedColor.Brush });
			}
		}
		else if (isPreviewShown)
		{
			Preview.FontSize = MessageText.FontSize;
			Preview.MaxLines = _maxPreviewLines;
			Preview.Foreground = _color.Brush;
			Preview.Inlines.Add(new Run { Text = Text.Replace(ValuePlaceholder, Value) });
		}
	}
}

using System.Windows.Input;
namespace FinanceTrackerApp.Controls;

public partial class ActionCard : ContentView
{
    // Property for the Icon text e.g + or OO
    public static readonly BindableProperty IconTextProperty = BindableProperty.Create(
        nameof(IconText), typeof(string), typeof(ActionCard), string.Empty);
    public string IconText
    {
        get { return (string)GetValue(IconTextProperty); }
        set { SetValue(IconTextProperty, value); }
    }

    // Property for the Text
    public static readonly BindableProperty TitleTextProperty = BindableProperty.Create(
        nameof(TitleText), typeof(string), typeof(ActionCard), string.Empty);
    public string TitleText
    {
        get {return (string)GetValue(TitleTextProperty);}
        set {SetValue(TitleTextProperty, value);}
    }

    // Property for Text Color
    public static readonly BindableProperty TitleColorProperty = BindableProperty.Create(
        nameof(TitleColor), typeof(Color), typeof(ActionCard), Colors.White);
    public Color TitleColor
    {
        get { return (Color)GetValue(TitleColorProperty); }
        set { SetValue(TitleColorProperty, value); }
    }

    // Property for the Border's Background Color
    public static readonly BindableProperty CardBackgroundProperty = BindableProperty.Create(
        nameof(CardBackground), typeof(Color), typeof(ActionCard), Color.FromArgb("#0F172A")); // Default dark blue
    public Color CardBackground
    {
        get { return (Color)GetValue(CardBackgroundProperty); }
        set { SetValue(CardBackgroundProperty, value); }
    }

    // Property for the Border's Stroke (Outline) Color
    public static readonly BindableProperty CardStrokeProperty = BindableProperty.Create(
        nameof(CardStroke), typeof(Color), typeof(ActionCard), Color.FromArgb("#1C60BF")); // Default blue outline
    public Color CardStroke
    {
        get { return (Color)GetValue(CardStrokeProperty); }
        set { SetValue(CardStrokeProperty, value); }
    }

    // Property for the Command
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command), typeof(ICommand), typeof(ActionCard), null);
    public ICommand Command
    {
        get { return (ICommand)GetValue(CommandProperty); }
        set { SetValue(CommandProperty, value); }
    }

    public ActionCard()
    {
        InitializeComponent();
    }
}
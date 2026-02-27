using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Windows.Input;
using Avalonia.Input;

namespace TaskOneThemes;

public partial class ShopCards : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<CostumControl, string>(nameof(Title), "Title");

    public static readonly StyledProperty<string> DescriptionProperty =
        AvaloniaProperty.Register<CostumControl, string>(nameof(Description), "Description");

    public static readonly StyledProperty<int> PriceProperty =
        AvaloniaProperty.Register<CostumControl, int>(nameof(Price), 0);

    public static readonly StyledProperty<IImage> ImageSourceProperty =
        AvaloniaProperty.Register<CostumControl, IImage>(nameof(ImageSource));

    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        AvaloniaProperty.Register<CostumControl, CornerRadius>(nameof(CornerRadius));

    public static readonly StyledProperty<IBrush> CardBackgroundProperty =
        AvaloniaProperty.Register<CostumControl, IBrush>(nameof(CardBackground), defaultValue: Brushes.White);

    public static readonly StyledProperty<IBrush> CardBorderBrushProperty =
        AvaloniaProperty.Register<CostumControl, IBrush>(nameof(CardBorderBrush), defaultValue: Brushes.LightGray);

    public static readonly StyledProperty<Thickness> CardBorderThicknessProperty =
        AvaloniaProperty.Register<CostumControl, Thickness>(nameof(CardBorderThickness));

    public static readonly StyledProperty<ICommand> CommandProperty =
        AvaloniaProperty.Register<CostumControl, ICommand>(nameof(Command));

    public static readonly StyledProperty<object> CommandParameterProperty =
        AvaloniaProperty.Register<CostumControl, object>(nameof(CommandParameter));

    public ShopCards()
    {
        InitializeComponent();
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public int Price
    {
        get => GetValue(PriceProperty);
        set => SetValue(PriceProperty, value);
    }

    public IImage ImageSource
    {
        get => GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
    }

    public CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public IBrush CardBackground
    {
        get => GetValue(CardBackgroundProperty);
        set => SetValue(CardBackgroundProperty, value);
    }

    public IBrush CardBorderBrush
    {
        get => GetValue(CardBorderBrushProperty);
        set => SetValue(CardBorderBrushProperty, value);
    }

    public Thickness CardBorderThickness
    {
        get => GetValue(CardBorderThicknessProperty);
        set => SetValue(CardBorderThicknessProperty, value);
    }

    public ICommand Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (e.Source is Button)
        {
            base.OnPointerPressed(e);

            if (Command is ICommand cmd && cmd.CanExecute(CommandParameter))
            {
                cmd.Execute(CommandParameter);
            }
        }
    }
}
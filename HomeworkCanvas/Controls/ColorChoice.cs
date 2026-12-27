using System;
using HomeworkCanvas.Models;
using HomeworkCanvas.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using SkiaSharp;
using Windows.UI;

namespace HomeworkCanvas.Controls;

public sealed class ColorChoice : Button
{
    private readonly Border _swatch;
    private readonly TextBlock _swatchGlyph;
    private readonly TextBlock _label;
    private readonly Flyout _flyout;
    private readonly TextBox _hexBox;
    private readonly Button _inheritButton;
    private Color? _selectedColor;
    private string _labelText = "颜色";
    private bool _compact;

    public event EventHandler<Color?>? ColorChanged;

    public ColorChoice()
    {
        MinHeight = 44;
        Padding = new Thickness(10, 6, 12, 6);
        CornerRadius = new CornerRadius(12);
        Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255));
        BorderBrush = new SolidColorBrush(Color.FromArgb(36, 255, 255, 255));
        BorderThickness = new Thickness(1);
        HorizontalContentAlignment = HorizontalAlignment.Left;

        _swatchGlyph = new TextBlock
        {
            FontSize = 8,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromArgb(220, 255, 255, 255)),
        };
        _swatch = new Border
        {
            Width = 24,
            Height = 24,
            CornerRadius = new CornerRadius(8),
            BorderThickness = new Thickness(1),
            BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
            Child = _swatchGlyph,
        };

        _label = new TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 13,
            Margin = new Thickness(8, 0, 0, 0),
            Text = _labelText,
        };

        var content = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            VerticalAlignment = VerticalAlignment.Center,
        };
        content.Children.Add(_swatch);
        content.Children.Add(_label);
        Content = content;

        _hexBox = new TextBox
        {
            PlaceholderText = "#22D3EE",
            MaxLength = 7,
            Width = 116,
            FontFamily = new FontFamily("Consolas"),
        };

        var flyoutContent = new StackPanel
        {
            Width = 296,
            Spacing = 10,
        };
        flyoutContent.Children.Add(new TextBlock
        {
            Text = Localization.T("选择颜色"),
            FontSize = 15,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 2),
        });

        var palettePanel = new WrapPanel
        {
            HorizontalSpacing = 8,
            VerticalSpacing = 8,
        };
        foreach (var hex in HomeworkPalette.Colors)
        {
            var color = UiColors.Parse(hex, Color.FromArgb(255, 255, 255, 255));
            var swatch = new Button
            {
                Width = 36,
                Height = 36,
                Padding = new Thickness(0),
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(color),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(Color.FromArgb(55, 0, 0, 0)),
                Tag = color,
            };
            ToolTipService.SetToolTip(swatch, hex);
            swatch.Click += (_, _) =>
            {
                SelectedColor = color;
                _flyout.Hide();
            };
            palettePanel.Children.Add(swatch);
        }

        flyoutContent.Children.Add(palettePanel);

        var hexRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Margin = new Thickness(0, 4, 0, 0),
        };
        hexRow.Children.Add(_hexBox);
        var apply = new Button
        {
            Content = Localization.T("应用"),
            MinHeight = 38,
            Padding = new Thickness(14, 4, 14, 4),
            CornerRadius = new CornerRadius(10),
        };
        apply.Click += (_, _) =>
        {
            if (SKColor.TryParse(_hexBox.Text, out var parsed))
            {
                SelectedColor = UiColors.ToUi(parsed);
                _flyout.Hide();
            }
        };
        hexRow.Children.Add(apply);
        flyoutContent.Children.Add(hexRow);

        _inheritButton = new Button
        {
            Content = Localization.T("跟随统一颜色"),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinHeight = 38,
            CornerRadius = new CornerRadius(10),
            Margin = new Thickness(0, 2, 0, 0),
            Visibility = Visibility.Collapsed,
        };
        _inheritButton.Click += (_, _) =>
        {
            SelectedColor = null;
            _flyout.Hide();
        };
        flyoutContent.Children.Add(_inheritButton);

        _flyout = new Flyout
        {
            Placement = FlyoutPlacementMode.Bottom,
            Content = flyoutContent,
        };
        _flyout.Opened += (_, _) =>
        {
            _hexBox.Text = _selectedColor.HasValue ? UiColors.ToHex(_selectedColor.Value) : "";
        };
        Flyout = _flyout;

        UpdateVisual();
    }

    public Color? SelectedColor
    {
        get => _selectedColor;
        set
        {
            if (_selectedColor == value)
            {
                return;
            }

            _selectedColor = value;
            UpdateVisual();
            ColorChanged?.Invoke(this, value);
        }
    }

    public string LabelText
    {
        get => _labelText;
        set
        {
            _labelText = value ?? "";
            _label.Text = Localization.T(_labelText);
        }
    }

    public bool Compact
    {
        get => _compact;
        set
        {
            _compact = value;
            _label.Visibility = value ? Visibility.Collapsed : Visibility.Visible;
            Padding = value ? new Thickness(8) : new Thickness(10, 6, 12, 6);
            HorizontalAlignment = value ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
            UpdateVisual();
        }
    }

    public bool AllowInherit
    {
        get => _inheritButton.Visibility == Visibility.Visible;
        set => _inheritButton.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateVisual()
    {
        if (_selectedColor.HasValue)
        {
            var color = _selectedColor.Value;
            _swatch.Background = new SolidColorBrush(color);
            _swatchGlyph.Text = "";
            _swatch.BorderBrush = new SolidColorBrush(Color.FromArgb(70, 255, 255, 255));
        }
        else
        {
            _swatch.Background = new SolidColorBrush(Color.FromArgb(22, 255, 255, 255));
            _swatchGlyph.Text = Localization.T("自动");
            _swatchGlyph.FontSize = 8;
            _swatch.BorderBrush = new SolidColorBrush(Color.FromArgb(55, 255, 255, 255));
        }

        if (!_compact)
        {
            _label.Text = Localization.T(_labelText);
        }
    }
}

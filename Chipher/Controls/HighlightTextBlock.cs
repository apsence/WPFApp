using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Chipher.Controls;

public sealed class HighlightTextBlock : TextBlock
{
    public static readonly DependencyProperty SourceTextProperty =
        DependencyProperty.Register(nameof(SourceText), typeof(string), typeof(HighlightTextBlock),
            new PropertyMetadata(string.Empty, OnChanged));

    public static readonly DependencyProperty SearchQueryProperty =
        DependencyProperty.Register(nameof(SearchQuery), typeof(string), typeof(HighlightTextBlock),
            new PropertyMetadata(string.Empty, OnChanged));

    public static readonly DependencyProperty HighlightBrushProperty =
        DependencyProperty.Register(nameof(HighlightBrush), typeof(Brush), typeof(HighlightTextBlock),
            new PropertyMetadata(new SolidColorBrush(Color.FromArgb(0x66, 0xF5, 0xC5, 0x18)))); // золото с альфой

    public string SourceText
    {
        get => (string)GetValue(SourceTextProperty);
        set => SetValue(SourceTextProperty, value);
    }

    public string SearchQuery
    {
        get => (string)GetValue(SearchQueryProperty);
        set => SetValue(SearchQueryProperty, value);
    }

    public Brush HighlightBrush
    {
        get => (Brush)GetValue(HighlightBrushProperty);
        set => SetValue(HighlightBrushProperty, value);
    }

    private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((HighlightTextBlock)d).Rebuild();

    private void Rebuild()
    {
        Inlines.Clear();

        var text = SourceText ?? string.Empty;
        if (text.Length == 0) return;

        var q = SearchQuery;
        if (string.IsNullOrEmpty(q))
        {
            Inlines.Add(new Run(text));
            return;
        }

        int index = 0;
        while (true)
        {
            int found = text.IndexOf(q, index, StringComparison.OrdinalIgnoreCase);
            if (found < 0)
            {
                if (index < text.Length)
                    Inlines.Add(new Run(text[index..]));
                break;
            }

            if (found > index)
                Inlines.Add(new Run(text[index..found]));

            Inlines.Add(new Run(text.Substring(found, q.Length))
            {
                Background = HighlightBrush
            });

            index = found + q.Length;
        }
    }
}

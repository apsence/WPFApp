using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chipher.Controls;

/// <summary>
/// Строка-карточка настроек: иконка + заголовок + описание слева,
/// произвольный Content справа (один контрол или StackPanel с несколькими).
/// </summary>
public class SettingsCard : ContentControl
{
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon), typeof(ImageSource), typeof(SettingsCard), new PropertyMetadata(null));

    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(SettingsCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
        nameof(Description), typeof(string), typeof(SettingsCard), new PropertyMetadata(string.Empty));

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }
    
    public string Title
    {
        get => (string)GetValue(TitleProperty); 
        set => SetValue(TitleProperty, value); 
    }
    
    public ImageSource? Icon
    {
        get => (ImageSource?)GetValue(IconProperty); 
        set => SetValue(IconProperty, value); 
    }
}

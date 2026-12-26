using System.Windows;
using System.Windows.Controls.Primitives;

namespace Chipher.Controls;

public class LinkButton : ButtonBase
{
    static LinkButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(LinkButton),
            new FrameworkPropertyMetadata(typeof(LinkButton)));
    }
}

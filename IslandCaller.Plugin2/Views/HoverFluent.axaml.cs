using Avalonia.Media;
using ClassIsland.Shared;
using IslandCaller.Helpers;
using Microsoft.Extensions.Logging;

namespace IslandCaller.Views;

public partial class HoverFluent : HoverWindowBase
{
    private readonly ILogger<HoverFluent> _logger = IAppHost.GetService<ILogger<HoverFluent>>();
    private readonly ScreenBrightnessHelper _screenBrightnessHelper = IAppHost.GetService<ScreenBrightnessHelper>();

    public HoverFluent()
    {
        InitializeComponent();
        InitializeHoverWindow(HoverControl, ScaledContent);
    }

    protected override void ApplyThemeTopmost()
    {
        // 次按钮背景透明，直接采样其所在区域的亮度自适应前景色
        var foreground = Colors.Black;
        if (HoverControl.IsSecondaryButtonEffectivelyEnabled
            && HoverControl.TryGetSecondaryButtonScreenRect(out var buttonRect)
            && _screenBrightnessHelper.TryGetAverageRelativeLuminance(buttonRect, out var luminance))
        {
            foreground = ScreenBrightnessHelper.GetRecommendedForeground(luminance);
        }

        if (HoverControl.IsSecondaryButtonEffectivelyEnabled)
        {
            HoverControl.SetSecondaryButtonForeground(foreground);
        }
        else
        {
            HoverControl.ResetSecondaryButtonForeground();
        }

        // 按钮下方标签同样按各自位置背景亮度自适应（深色背景白字、浅色背景黑字）
        HoverControl.ApplyLabelsForegroundTheme(_screenBrightnessHelper);
        _logger.LogTrace("已更新 Fluent 悬浮窗前景色。");
    }
}

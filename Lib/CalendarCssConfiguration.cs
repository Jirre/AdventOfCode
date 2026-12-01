using AngleSharp;
using AngleSharp.Css;

namespace AdventOfCode;

static class CalendarCssConfiguration {
    public static IConfiguration WithCalendarCss(this IConfiguration configuration) {
        return configuration.WithCss().WithRenderDevice(new DefaultRenderDevice {
            DeviceWidth = 1024,
            DeviceHeight = 768,
            ViewPortWidth = 1024,
            ViewPortHeight = 768
        });
    }
}
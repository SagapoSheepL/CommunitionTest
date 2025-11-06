using AtomUI.Controls;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using AtomUI.Theme.Language;
using Avalonia;
using Avalonia.ReactiveUI;

namespace CommunicationTestTool;

public class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        BuildAvaloniaApp() .StartWithClassicDesktopLifetime(args);
    }
    
    private static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>()
            .UseReactiveUI()
            .UsePlatformDetect()
            .WithAlibabaSansFont()
            .With(new Win32PlatformOptions())
            .UseAtomUI(builder =>
            {
                builder.WithDefaultLanguageVariant(LanguageVariant.zh_CN);
                builder.WithDefaultTheme(IThemeManager.DEFAULT_THEME_ID);
                builder.UseOSSControls();
            })
            .LogToTrace();
    }
}
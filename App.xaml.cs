using System.Windows;
using ControlzEx.Theming;

namespace ABPlayerSuite
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ThemeManager.Current.ChangeTheme(this, ThemeManager.BaseColorDark, "Steel");
        }
    }
}

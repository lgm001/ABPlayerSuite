using System.Windows;

namespace ABPlayerSuite
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            MahAppsSteelTheme.EnsureInitialDark(this);
            base.OnStartup(e);
        }
    }
}

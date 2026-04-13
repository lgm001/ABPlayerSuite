using System.Windows;

namespace ABPlayerSuite
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            ThemeManagerEx.EnsureThemeSlot(this);
            base.OnStartup(e);
        }
    }
}

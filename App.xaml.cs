using System.Windows;
using ABPlayerSuite.Audio;
using ControlzEx.Theming;

namespace ABPlayerSuite
{
    public partial class App : Application
    {
        public MediaPlaybackService MediaPlayback { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            MediaPlayback = new MediaPlaybackService();
            ThemeManager.Current.ChangeTheme(this, ThemeManager.BaseColorDark, "Steel");
        }
    }
}

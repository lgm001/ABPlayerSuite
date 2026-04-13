using System.Windows;
using System.Windows.Controls;

namespace ABPlayerSuite.Player
{
    public partial class PlayerTransportBar : UserControl
    {
        public PlayerTransportBar()
        {
            InitializeComponent();
        }

        private void PlaceholderTransport_Click(object sender, RoutedEventArgs e)
        {
            // Playback wiring comes later; keep UI responsive for now.
        }
    }
}

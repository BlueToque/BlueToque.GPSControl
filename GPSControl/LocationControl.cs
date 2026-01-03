using BlueToque.NMEA;
using System.Windows.Forms;

namespace BlueToque.GPSControl
{
    public partial class LocationControl : UserControl
    {
        public LocationControl() => InitializeComponent();

        /// <summary>
        /// start receiving data
        /// </summary>
        /// <param name="nmea"></param>
        public void Start(Interpreter nmea) => nmea.PositionReceived += PositionReceived;

        /// <summary>
        /// format and display the 
        /// </summary>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        void PositionReceived(object sender, Position position) => myLatLonTextBox.Text = $"{position.Lat:##0.##}, {position.Lon:##0.##}";

    }
}

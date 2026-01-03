using BlueToque.NMEA;
using System.Windows.Forms;

namespace BlueToque.GPSControl
{
    public partial class SpeedControl : UserControl
    {
        public SpeedControl() => InitializeComponent();

        #region public methods
        /// <summary>
        /// start receiving data
        /// </summary>
        /// <param name="nmea"></param>
        public void Start(Interpreter nmea) => nmea.SpeedReceived += Nmea_SpeedReceived;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="var"></param>
        void Nmea_SpeedReceived(object sender, float var)
        {
            if (this.InvokeRequired)
            {
                BeginInvoke((MethodInvoker)delegate ()
                          {
                              mySpeedGauge.Value = var;
                              mySpeedLabel.Text = $"{var:##0.#} km/h";
                          });
                return;
            }

            mySpeedGauge.Value = var;
            mySpeedLabel.Text = $"{var} km/h";
        }

        #endregion

    }
}

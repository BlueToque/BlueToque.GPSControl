using BlueToque.NMEA;
using System.Windows.Forms;

namespace BlueToque.GPSControl
{
    public partial class TextControl : UserControl
    {
        public TextControl() => InitializeComponent();

        #region public methods

        /// <summary>
        /// start receiving data
        /// </summary>
        /// <param name="nmea"></param>
        public void Start(Interpreter nmea) => nmea.RawString += Nmea_RawString;

        /// <summary>
        /// handle a raw string
        /// </summary>
        /// <param name="var"></param>
        void Nmea_RawString(object sender, string var)
        {
            myRichTextBox.AppendText($"{var}\r\n");
            myRichTextBox.ScrollToCaret();
        }

        #endregion

    }
}

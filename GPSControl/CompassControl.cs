using System.Windows.Forms;

namespace BlueToque.GPSControl
{
    /// <summary>
    /// Compass control shows current heading
    /// </summary>
    public partial class CompassControl : UserControl
    {
        public CompassControl() => InitializeComponent();

        #region public methods

        public void UpdateMagVar(float var) => myDeclinationLabel.Text = var.ToString("##0.#°");

        public void UpdateBearing(float var)
        {
            if (var >= 360)
                var -= 360;
            this.myGauge.Value = var;
        }
        #endregion

    }
}

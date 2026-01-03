using System.ComponentModel;
using System.Windows.Forms;

namespace BlueToque.GPSControl
{
    public partial class CompassControl2 : UserControl
    {
        public CompassControl2()
        {
            InitializeComponent();
            ResizeRedraw = true;
        }

        double m_bearing;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Bearing
        {
            get => m_bearing;
            set
            {
                if (value >= 360)
                    m_bearing -= 360;
                else
                    m_bearing = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Update the bearing and refresh the control
        /// </summary>
        /// <param name="var"></param>
        public void UpdateBearing(float var) => Bearing = var;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Compass.DrawCompass(e.Graphics, this.Size, Bearing);
        }
    }
}

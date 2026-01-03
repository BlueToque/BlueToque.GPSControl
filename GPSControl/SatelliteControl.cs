using BlueToque.NMEA;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace BlueToque.GPSControl
{
    /// <summary>
    /// A control to display a collection of satellites
    /// </summary>
    public partial class SatelliteControl : UserControl
    {
        public SatelliteControl()
        {
            InitializeComponent();
            ResizeRedraw = true;
        }

        readonly SatelliteList m_satellites = new();

        #region private methods

        /// <summary>
        /// Draw the satellites
        /// </summary>
        private void DrawSatellites(Graphics g)
        {
            try
            {
                int radius = ClientRectangle.Width > ClientRectangle.Height ? ClientRectangle.Height : ClientRectangle.Width;

                int xDraw = radius == ClientRectangle.Width ? 1 : (ClientRectangle.Width - radius) / 2;// ClientRectangle.Width > ClientRectangle.Height ? : 1;

                using (var b = new SolidBrush(BackColor))
                    g.FillRectangle(b, ClientRectangle);

                // increase the drawing quality
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (SolidBrush b4 = new(Color.White))
                    g.FillEllipse(b4, xDraw, 1, radius - 2, radius - 2);

                using Pen p = new(Color.DarkSlateGray, 2);
                g.DrawEllipse(p, xDraw, 1, radius - 2, radius - 2);
                g.DrawEllipse(p, xDraw + (radius / 4), radius / 4, radius / 2, radius / 2);

                g.DrawLine(p, xDraw + (radius / 2), 1, xDraw + (radius / 2), radius);
                g.DrawLine(p, xDraw, radius / 2, xDraw + radius, radius / 2);

                StringFormat fmt = new();// { Alignment = StringAlignment.Center };
                g.DrawString("N", Font, Brushes.Black, xDraw + (radius / 2), 1, fmt);
                g.DrawString("S", Font, Brushes.Black, xDraw + (radius / 2), radius - 15, fmt);
                g.DrawString("E", Font, Brushes.Black, xDraw + 2, radius / 2, fmt);
                g.DrawString("W", Font, Brushes.Black, xDraw + (radius - 15), radius / 2, fmt);


                foreach (SatelliteType satellite in m_satellites)
                {
                    int azi = satellite.Azimuth;
                    int eli = satellite.Elevation;

                    double r = Math.Cos((eli * Math.PI) / 180.0);
                    double x = r * Math.Sin((azi * Math.PI) / 180.0) / 2;
                    double y = r * -Math.Cos((azi * Math.PI) / 180.0) / 2;

                    SizeF size = g.MeasureString(satellite.ID.ToString(), Font);

                    x = x * radius + radius / 2 + xDraw;
                    y = y * radius + radius / 2;

                    Rectangle rect = new((int)x, (int)y, 0, 0);
                    rect.Inflate(new Size(8, 6));

                    if (satellite.Power <= 10)
                        g.FillRectangle(Brushes.Red, rect);
                    else if (satellite.Power <= 30)
                        g.FillRectangle(Brushes.Yellow, rect);
                    else if (satellite.Power > 30)
                        g.FillRectangle(Brushes.Green, rect);


                    g.DrawRectangle(Pens.Black, rect);
                    if (satellite.ID > 0 && satellite.ID <= 32) g.DrawRectangle(Pens.Black, rect);
                    else if (satellite.ID > 32 && satellite.ID < 65) g.DrawRectangle(Pens.Orange, rect);
                    else if (satellite.ID >= 65 && satellite.ID <= 96) g.DrawRectangle(Pens.Blue, rect);
                    else g.DrawRectangle(Pens.Red, rect);

                    Rectangle stringRect = new(new Point((int)x, (int)y), new Size(0, 0));
                    stringRect.Inflate(size.ToSize());
                    g.DrawString(satellite.ID.ToString(), Font, Brushes.Black, stringRect, new StringFormat()
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    });
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("error drawing {0}", ex);
            }
        }

        #endregion

        #region public methods

        public void Update(Satellite sat)
        {
            try
            {
                var satellite = m_satellites.FirstOrDefault(x => x.ID == sat.pseudoRandomCode);
                if (satellite != null)
                    satellite.Update(sat.azimuth, sat.elevation, sat.signalToNoiseRatio);
                else
                    m_satellites.Add(new SatelliteType(sat.pseudoRandomCode, sat.azimuth, sat.elevation, sat.signalToNoiseRatio));
                Invalidate();
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error updating SatelliteControl:\r\b{0}", ex);
            }
        }

        #endregion

        /// <summary>
        /// Override the paint method to draw the satellites
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawSatellites(e.Graphics);
        }
    }
}

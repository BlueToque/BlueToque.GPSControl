using BlueToque.NMEA;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace BlueToque.GPSControl
{
    public partial class SatelliteListView : UserControl
    {
        public SatelliteListView()
        {
            InitializeComponent();
            satelliteListBindingSource.DataSource = m_satellites;
        }

        readonly BindingList<SatelliteType> m_satellites = new();

        #region public methods

        public void Update(Satellite sat)
        {
            try
            {
                var satellite = m_satellites.FirstOrDefault(x => x.ID == sat.pseudoRandomCode);
                if (satellite == null)
                    m_satellites.Add(new SatelliteType(sat.pseudoRandomCode, sat.azimuth, sat.elevation, sat.signalToNoiseRatio));
                else
                    satellite.Update(sat.azimuth, sat.elevation, sat.signalToNoiseRatio);

                if (this.InvokeRequired)
                {
                    myDataGridView.Invalidate();
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error updating SatelliteListView:\r\b{0}", ex);
            }
        }

        #endregion

        private void DataGridView_SelectionChanged(object sender, EventArgs e) => myDataGridView.ClearSelection();
    }
}

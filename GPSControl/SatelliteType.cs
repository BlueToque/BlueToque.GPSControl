using System.Collections.ObjectModel;
using System.Linq;

namespace BlueToque.GPSControl
{
    /// <summary>
    /// Satellitetype contains a satellite's id, azimuth, elevation, and power.
    /// It can be constructed, or updated.
    /// </summary>
    public partial class SatelliteType
    {
        public SatelliteType() { }

        public SatelliteType(int id, int elevation, int azimuth, int power)
        {
            ID = id;
            Elevation = elevation;
            Azimuth = azimuth;
            Power = power;
        }

        public void Update(int elevation, int azimuth, int power)
        {
            Elevation = elevation;
            Azimuth = azimuth;
            Power = power;
        }
    }

    /// <summary>
    /// A list of satellites (above)
    /// </summary>
    public class SatelliteList : ObservableCollection<SatelliteType>
    {
        public bool Contains(int id) => (this.FirstOrDefault(x => x.ID == id) != null);
    }
}

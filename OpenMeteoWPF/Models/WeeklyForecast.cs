using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenMeteoWPF.Models
{
    public class WeeklyForecast
    {
        public Hourly hourly { get; set; }

        public WeeklyForecast(Hourly hourly)
        {
            this.hourly = hourly;
        }
    }
    public class Hourly
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }
    }

}

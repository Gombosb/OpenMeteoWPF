using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenMeteoWPF.Models
{
    public class Hetnapos
    {
        public Hourly hourly { get; set; }
        public Daily daily { get; set; }

        public Hetnapos() { }

        public Hetnapos(Hourly hourly, Daily daily)
        {
            this.hourly = hourly;
            this.daily = daily;
        }
    }
    public class Hourly
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }
        public List<double> precipitation{get; set;}
    }
    public class Daily
    {
        public List<string> time { get; set; }
        public List<string> sunrise { get; set; }
        public List<string> sunset { get; set; }
    }


}

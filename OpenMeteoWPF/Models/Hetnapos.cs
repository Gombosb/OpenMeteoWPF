using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenMeteoWPF.Models
{
    public class Hetnapos
    {
        public Hourly? hourly { get; set; }

        public Hetnapos() { }
    }

    public class Hourly
    {
        public List<string> time { get; set; } = new();
        public List<double> temperature_2m { get; set; } = new();
        public List<double> precipitation { get; set; } = new();
    }
}
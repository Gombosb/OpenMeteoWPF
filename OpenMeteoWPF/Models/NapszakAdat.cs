using System;
using System.Collections.Generic;

namespace OpenMeteoWPF.Models
{
    public class NapszakAdat
    {
        public NapiNapszak? daily { get; set; }
    }

    public class NapiNapszak
    {
        public List<string> time { get; set; } = new();
        public List<string> sunrise { get; set; } = new();
        public List<string> sunset { get; set; } = new();
    }
}
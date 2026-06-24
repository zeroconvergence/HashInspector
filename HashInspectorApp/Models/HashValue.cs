using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Models
{
    public class HashValue
    {
        public string Algorithm { get; set; } = string.Empty;
        public string HashString { get; set; } = string.Empty;
        public DateTime CalculationDate { get; set; }
    }
}

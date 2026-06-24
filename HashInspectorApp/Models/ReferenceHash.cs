using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Models
{
    public class ReferenceHash
    {
        public string FilePath { get; set; } = string.Empty;
        public string Algorithm { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}

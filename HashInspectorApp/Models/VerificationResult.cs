using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Models
{
    public class VerificationResult
    {
        public string FilePath { get; set; } = string.Empty;
        public bool Match { get; set; }
        public string Algorithm { get; set; } = string.Empty;
        public string CurrentHash { get; set; } = string.Empty;
        public string ReferenceHash { get; set; } = string.Empty;
        public DateTime VerificationDate { get; set; }

        public string Status
        {
            get { return Match ? "Match" : "Mismatch"; }
        }
    }
}

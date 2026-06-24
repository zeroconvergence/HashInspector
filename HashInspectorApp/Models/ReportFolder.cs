using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Models
{
    public class ReportFolder
    {
        public string FolderPath { get; set; }
        public string Algorithm { get; set; }
        public string FolderHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public FolderTreeNode Tree { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Models
{
    public class FolderTreeNode
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public bool IsFile { get; set; }

        public long Size { get; set; }
        public DateTime LastModified { get; set; }

        public string Hash { get; set; }

        public List<FolderTreeNode> Children { get; set; } = new List<FolderTreeNode>();
    }
}

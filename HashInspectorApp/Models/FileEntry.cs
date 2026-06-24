using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Models
{
    public class FileEntry
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName => Path.GetFileName(FilePath);
        public long FileSize => File.Exists(FilePath) ? new FileInfo(FilePath).Length : 0;
    }
}

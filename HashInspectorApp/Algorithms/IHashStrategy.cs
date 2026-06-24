using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Algorithms
{
    public interface IHashStrategy
    {
        string Name { get; }
        string ComputeHash(string filePath); 
    }
}

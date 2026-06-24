using HashInspectorApp.Algorithms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Services
{
    public class HashContext
    {
        private IHashStrategy _strategy;

        public void SetStrategy(IHashStrategy strategy)
        {
            _strategy = strategy;
        }

        public string ComputeHash(string filePath)
        {
            if (_strategy == null)
            {
                throw new InvalidOperationException("Алгоритм хешування не вибрано.");
            }

            return _strategy.ComputeHash(filePath);
        }

        public string GetCurrentAlgorithmName()
        {
            return _strategy?.Name ?? "N/A";
        }
    }
}

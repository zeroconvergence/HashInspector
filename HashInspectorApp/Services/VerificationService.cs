using HashInspectorApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Services
{
    public class VerificationService
    {
        public VerificationResult CreateResult(string filePath, string algorithm, string currentHash, ReferenceHash reference)
        {
            bool match = string.Equals(currentHash, reference.Hash, StringComparison.OrdinalIgnoreCase);

            return new VerificationResult
            {
                FilePath = filePath,
                Algorithm = algorithm,
                CurrentHash = currentHash,
                ReferenceHash = reference.Hash,
                Match = match,
                VerificationDate = DateTime.Now
            };
        }
    }
}

using HashInspectorApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Services
{
    public class ReferenceStorage
    {
        private const string StorageFile = "reference_hashes.txt";

        public void SaveReference(ReferenceHash hash)
        {
            var all = LoadAll().ToList();

            var existing = all.FirstOrDefault(r =>
                r.FilePath.Equals(hash.FilePath, StringComparison.OrdinalIgnoreCase) &&
                r.Algorithm.Equals(hash.Algorithm, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                existing.Hash = hash.Hash;
                existing.CreatedAt = hash.CreatedAt;
            }
            else
            {
                all.Add(hash);
            }

            WriteAll(all);
        }

        public ReferenceHash GetReference(string filePath, string algorithm)
        {
            var all = LoadAll();
            return all.FirstOrDefault(r =>
                r.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase) &&
                r.Algorithm.Equals(algorithm, StringComparison.OrdinalIgnoreCase));
        }

        private IEnumerable<ReferenceHash> LoadAll()
        {
            if (!File.Exists(StorageFile))
                yield break;

            foreach (var line in File.ReadAllLines(StorageFile))
            {
                if (string.IsNullOrEmpty(line))
                    continue;
                var parts = line.Split('|');
                if (parts.Length < 4)
                    continue;

                yield return new ReferenceHash
                {
                    FilePath = parts[0],
                    Algorithm = parts[1],
                    Hash = parts[2],
                    CreatedAt = DateTime.TryParse(parts[3], out var dt) ? dt : DateTime.MinValue
                };
            }
        }

        private void WriteAll(IEnumerable<ReferenceHash> hashes)
        {
            var lines = hashes.Select(h => $"{h.FilePath}|{h.Algorithm}|{h.Hash}|{h.CreatedAt:O}");
            File.WriteAllLines(StorageFile, lines);
        }
    }
}

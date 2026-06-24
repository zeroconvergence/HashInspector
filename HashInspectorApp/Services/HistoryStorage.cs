using HashInspectorApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HashInspectorApp.Services
{
    public class HistoryStorage
    {
        private readonly string _path = "history.json";
        private List<VerificationResult> _results;

        public HistoryStorage()
        {
            if (File.Exists(_path))
            {
                try
                {
                    _results = JsonSerializer.Deserialize<List<VerificationResult>>(File.ReadAllText(_path))
                               ?? new List<VerificationResult>();
                } catch
                {
                    _results = new List<VerificationResult>();
                }
            } else
            {
                _results = new List<VerificationResult>();
            }
        }

        public void SaveResult(VerificationResult result)
        {
            _results.Add(result);

            var json = JsonSerializer.Serialize(_results, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_path, json);
        }

        public void Clear()
        {
            _results.Clear();

            var json = JsonSerializer.Serialize(_results, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_path, json);
        }

        public List<VerificationResult> GetAll()
        {
            return _results;
        }
    }
}

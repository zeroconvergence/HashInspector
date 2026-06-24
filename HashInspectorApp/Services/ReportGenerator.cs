using HashInspectorApp.Models;
using HashInspectorApp.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HashInspectorApp.Services
{
    public class ReportGenerator
    {
        public ReportFile GenerateReport(VerificationResult result)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string reportsDir = Path.Combine(baseDir, "Reports");

            if (!Directory.Exists(reportsDir))
                Directory.CreateDirectory(reportsDir);

            string fileName =
                $"report_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";

            string fullPath = Path.Combine(reportsDir, fileName);

            var json = JsonSerializer.Serialize(result, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(fullPath, json);

            return new ReportFile
            {
                FilePath = fullPath,
                CreatedAt = DateTime.Now,
                Format = "JSON"
            };
        }

        public ReportFile GenerateFolderReport(
    string folderPath,
    string algorithm,
    string folderHash,
    HashContext context)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string reportsDir = Path.Combine(baseDir, "Reports");

            if (!Directory.Exists(reportsDir))
                Directory.CreateDirectory(reportsDir);

            var helper = new FolderTreeHelper(context);

            var report = new ReportFolder
            {
                FolderPath = folderPath,
                Algorithm = algorithm,
                FolderHash = folderHash,
                CreatedAt = DateTime.Now,
                Tree = helper.BuildTree(folderPath)
            };

            string fileName = $"folder_report_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";
            string fullPath = Path.Combine(reportsDir, fileName);

            var json = JsonSerializer.Serialize(
                report,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(fullPath, json);

            return new ReportFile
            {
                FilePath = fullPath,
                CreatedAt = DateTime.Now,
                Format = "JSON"
            };
        }
    }
}

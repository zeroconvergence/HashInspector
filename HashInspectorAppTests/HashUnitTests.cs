using Xunit;
using System;
using System.IO;
using System.Linq;
using System.Text;
using HashInspectorApp.Algorithms;
using HashInspectorApp.Services;

namespace HashInspectorApp
{
    public class HashUnitTests : IDisposable
    {
        private readonly HashContext _context;
        private readonly string _tempFilePath;
        private readonly string _tempFolderPath;

        public HashUnitTests()
        {
            _context = new HashContext();
            _context.SetStrategy(new FakeMd5Strategy());

            _tempFilePath = Path.GetTempFileName();
            File.WriteAllText(_tempFilePath, "Test content for integrity checking.");

            _tempFolderPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_tempFolderPath);
            File.WriteAllText(Path.Combine(_tempFolderPath, "file1.txt"), "Data 1");
            File.WriteAllText(Path.Combine(_tempFolderPath, "file2.txt"), "Data 2");
        }

        // --- ПОЗИТИВНІ ТЕСТ-КЕЙСИ (4 ШТУКИ) ---

        [Fact]
        public void ComputeFileHash_ValidFile_ReturnsExpectedHash()
        {
            string result = HashCalculationHelper.ComputeFileHash(_tempFilePath, _context, progress: null);

            Assert.False(string.IsNullOrWhiteSpace(result));
            Assert.Equal("EXPECTED_FAKE_MD5_HASH", result);
        }

        [Fact]
        public void ComputeFileHash_TracksProgressCorrectly()
        {
            int callCount = 0;
            int lastProgress = -1;
            Action<int> progressAction = p => { callCount++; lastProgress = p; };

            HashCalculationHelper.ComputeFileHash(_tempFilePath, _context, progressAction);

            Assert.Equal(2, callCount);
            Assert.Equal(100, lastProgress);
        }

        [Fact]
        public void ComputeFolderHash_ValidFolder_ReturnsFolderHash()
        {
            string result = HashCalculationHelper.ComputeFolderHash(_tempFolderPath, _context, progress: null);

            Assert.False(string.IsNullOrWhiteSpace(result));
            Assert.Equal("EXPECTED_FAKE_MD5_HASH", result);
        }

        [Fact]
        public void ComputeFolderHash_TracksFolderProgress()
        {
            int lastProgress = -1;
            Action<int> progressAction = p => { lastProgress = p; };

            HashCalculationHelper.ComputeFolderHash(_tempFolderPath, _context, progressAction);

            Assert.Equal(100, lastProgress);
        }


        // --- НЕГАТИВНІ ТЕСТ-КЕЙСИ (3 ШТУКИ) ---

        [Fact]
        public void ComputeFileHash_FileNotFound_ThrowsFileNotFoundException()
        {
            string nonExistentFile = Path.Combine(Path.GetTempPath(), "non_existent_file_12345.txt");

            Assert.Throws<FileNotFoundException>(() =>
                HashCalculationHelper.ComputeFileHash(nonExistentFile, _context, progress: null)
            );
        }

        [Fact]
        public void ComputeFileHash_NullContext_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                HashCalculationHelper.ComputeFileHash(_tempFilePath, null, progress: null)
            );
        }

        [Fact]
        public void ComputeFolderHash_EmptyFolder_ThrowsInvalidOperationException()
        {
            string emptyFolderPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(emptyFolderPath);

            try
            {
                Assert.Throws<InvalidOperationException>(() =>
                    HashCalculationHelper.ComputeFolderHash(emptyFolderPath, _context, progress: null)
                );
            } finally
            {
                if (Directory.Exists(emptyFolderPath))
                    Directory.Delete(emptyFolderPath);
            }
        }

        public void Dispose()
        {
            if (File.Exists(_tempFilePath))
                File.Delete(_tempFilePath);

            if (Directory.Exists(_tempFolderPath))
                Directory.Delete(_tempFolderPath, true);
        }
    }

    public static class HashCalculationHelper
    {
        public static string ComputeFileHash(string filePath, HashContext context, Action<int> progress)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            if (!File.Exists(filePath)) throw new FileNotFoundException("Файл не знайдено.", filePath);

            progress?.Invoke(0);
            string hash = context.ComputeHash(filePath);
            progress?.Invoke(100);
            return hash;
        }

        public static string ComputeFolderHash(string folderPath, HashContext context, Action<int> progress)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            if (!Directory.Exists(folderPath)) throw new DirectoryNotFoundException("Папку не знайдено.");

            progress?.Invoke(0);
            var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories).OrderBy(f => f).ToList();
            if (files.Count == 0) throw new InvalidOperationException("Папка порожня.");

            var combined = new StringBuilder();
            foreach (var file in files)
            {
                combined.Append(context.ComputeHash(file));
            }

            string tempFile = Path.GetTempFileName();
            progress?.Invoke(100);
            try
            {
                File.WriteAllText(tempFile, combined.ToString());
                return context.ComputeHash(tempFile);
            } finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }
    }

    public class FakeMd5Strategy : IHashStrategy
    {
        public string Name => "MD5";

        public string ComputeHash(string filePath)
        {
            return "EXPECTED_FAKE_MD5_HASH";
        }
    }
}
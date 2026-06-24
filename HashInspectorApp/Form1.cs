using HashInspectorApp.Algorithms;
using HashInspectorApp.Models;
using HashInspectorApp.Services;
using HashInspectorApp.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HashInspectorApp
{
    public partial class Form1 : Form
    {
        private readonly HashContext _hashContext = new HashContext();
        private readonly ReferenceStorage _referenceStorage = new ReferenceStorage();
        private readonly VerificationService _verificationService = new VerificationService();
        private readonly HistoryStorage _historyStorage = new HistoryStorage();
        private readonly ReportGenerator _reportGenerator = new ReportGenerator();
        private readonly Logger _logger = new Logger();

        private string _currentFilePath = string.Empty;
        private string _currentHash = string.Empty;
        private string _currentAlgorithm = string.Empty;
        private string _lastFolderPath;

        public Form1()
        {
            InitializeComponent();
            LoadAlgorithms();

            lblStatus.Text = "Статус: очікування дій користувача…";
        }

        public void LoadAlgorithms()
        {
            cmbAlgorithm.Items.Clear();
            cmbAlgorithm.Items.Add("SHA-256");
            cmbAlgorithm.Items.Add("SHA-1");
            cmbAlgorithm.Items.Add("MD5");
            cmbAlgorithm.Items.Add("SHA-3");
            cmbAlgorithm.Items.Add("CRC-32");
            cmbAlgorithm.SelectedIndex = 0;
        }

        public static string ComputeFileHash(
    string filePath,
    HashContext context,
    Action<int> progress)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл не знайдено.", filePath);

            progress?.Invoke(0);

            string hash = context.ComputeHash(filePath);

            progress?.Invoke(100);

            return hash;
        }

        public static string ComputeFolderHash(string folderPath, HashContext context, Action<int> progress)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException("Папку не знайдено.");

            progress?.Invoke(0);

            var files = Directory
                .GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                .OrderBy(f => f)
                .ToList();

            if (files.Count == 0)
                throw new InvalidOperationException("Папка порожня.");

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
                File.Delete(tempFile);
            }
        }

        private void UpdateFileInfo()
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath))
            {
                return;
            }

            if (File.Exists(_currentFilePath))
            {
                var fi = new FileInfo(_currentFilePath);

                lblFileName.Text = $"Файл: {fi.Name}";
                lblFileSize.Text = $"Розмір: {FormatSize(fi.Length)}";
                lblFileDate.Text = $"Дата зміни: {fi.LastWriteTime}";
                lblCount.Text = "Файлів: 1";

                var reference = _referenceStorage.GetReference(_currentFilePath, _currentAlgorithm);
                lblReferenceStatus.Text = reference == null
                    ? "Еталон: відсутній"
                    : $"Еталон: існує ({reference.Algorithm})";

                return;
            }

            if (Directory.Exists(_currentFilePath))
            {
                var di = new DirectoryInfo(_currentFilePath);

                FileInfo[] files;
                try
                {
                    files = di.GetFiles("*.*", SearchOption.AllDirectories);
                } catch
                {
                    files = Array.Empty<FileInfo>();
                }

                int fileCount = files.Length;
                long totalSize = files.Sum(f => f.Length);

                DateTime lastChange = fileCount > 0
                    ? files.Max(f => f.LastWriteTime)
                    : di.LastWriteTime;

                lblFileName.Text = $"Папка: {di.Name}";
                lblFileSize.Text = $"Сумарний розмір: {FormatSize(totalSize)}";
                lblFileDate.Text = $"Остання зміна: {lastChange}";
                lblCount.Text = $"Файлів: {fileCount}";

                var reference = _referenceStorage.GetReference(_currentFilePath, _currentAlgorithm);
                lblReferenceStatus.Text = reference == null
                    ? "Еталон папки: відсутній"
                    : $"Еталон папки: існує ({reference.Algorithm})";

                return;
            }
        }

        private string FormatSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        private void SetStrategyFromCombo()
        {
            var selected = cmbAlgorithm.SelectedItem?.ToString() ?? "SHA-256";

            switch (selected)
            {
                case "SHA-256": _hashContext.SetStrategy(new Sha256Strategy()); break;
                case "SHA-1": _hashContext.SetStrategy(new Sha1Strategy()); break;
                case "MD5": _hashContext.SetStrategy(new Md5Strategy()); break;
                case "SHA-3": _hashContext.SetStrategy(new Sha3Strategy()); break;
                case "CRC-32": _hashContext.SetStrategy(new Crc32Strategy()); break;
            }

            _currentAlgorithm = selected;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            var choice = MessageBox.Show(
        "Що ви хочете хешувати?\n\nТак — файл\nНі — папку",
        "Вибір обʼєкта",
        MessageBoxButtons.YesNoCancel,
        MessageBoxIcon.Question);

            if (choice == DialogResult.Cancel)
                return;

            if (choice == DialogResult.Yes)
            {
                var dlg = new OpenFileDialog
                {
                    Title = "Виберіть файл"
                };

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                _currentFilePath = dlg.FileName;
                txtFilePath.Text = dlg.FileName;

                lblStatus.Text = "Файл вибрано.";
                lblStatus.ForeColor = Color.DarkGreen;
            }
            else
            {
                using (var dlg = new FolderBrowserDialog())
                {
                    dlg.Description = "Виберіть папку";

                    if (!string.IsNullOrWhiteSpace(_lastFolderPath) &&
                        Directory.Exists(_lastFolderPath))
                    {
                        dlg.SelectedPath = _lastFolderPath;
                    }

                    if (dlg.ShowDialog() != DialogResult.OK)
                        return;

                    _currentFilePath = dlg.SelectedPath;
                    txtFilePath.Text = dlg.SelectedPath;
                    _lastFolderPath = dlg.SelectedPath;

                    lblStatus.Text = "Папку вибрано.";
                    lblStatus.ForeColor = Color.DarkGreen;
                }
            }

            progressBar1.Value = 100;
            progressBar1.Visible = true;

            SetStrategyFromCombo();
            UpdateFileInfo();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath))
            {
                lblStatus.Text = "Спочатку виберіть файл або папку.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            SetStrategyFromCombo();

            progressBar1.Value = 0;
            progressBar1.Visible = true;

            try
            {
                if (File.Exists(_currentFilePath))
                {
                    _currentHash = ComputeFileHash(
                        _currentFilePath,
                        _hashContext,
                        percent =>
                        {
                            progressBar1.Value = percent;
                            lblStatus.Text = $"Обчислення хешу файлу… {percent}%";
                        });
                }
                else if (Directory.Exists(_currentFilePath))
                {
                    _currentHash = ComputeFolderHash(
                        _currentFilePath,
                        _hashContext,
                        percent =>
                        {
                            progressBar1.Value = percent;
                            lblStatus.Text = $"Обчислення хешу папки… {percent}%";
                        });
                } else
                {
                    MessageBox.Show("Шлях не є ні файлом, ні папкою.");
                    return;
                }

                txtHash.Text = _currentHash;

                lblStatus.Text = "Хеш обчислено успішно.";
                lblStatus.ForeColor = Color.DarkGreen;
            } catch (Exception ex)
            {
                lblStatus.Text = "Помилка обчислення під час обчислення хешу.";
                lblStatus.ForeColor = Color.DarkRed;
            } finally
            {
                progressBar1.Value = 100;
                progressBar1.Visible = true;
            }

            UpdateFileInfo();
        }

        private void btnCopyHash_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHash.Text))
            {
                lblStatus.Text = "Хеш відсутній.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            try
            {
                Clipboard.SetText(txtHash.Text);

                lblStatus.Text = "Хеш успішно скопійовано.";
                lblStatus.ForeColor = Color.DarkGreen;
            } catch (Exception ex)
            {
                lblStatus.Text = "Помилка копіювання хешу.";
                lblStatus.ForeColor = Color.DarkRed;
            }
        }

        private void btnCompareClipboard_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHash.Text))
            {
                lblStatus.Text = "Хеш не обчислено.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            try
            {
                if (!Clipboard.ContainsText())
                {
                    lblStatus.Text = "Буфер обміну порожній.";
                    lblStatus.ForeColor = Color.DarkRed;
                    return;
                }

                string clipboardText = Clipboard.GetText()?.Trim();

                if (string.IsNullOrEmpty(clipboardText))
                {
                    lblStatus.Text = "Некоректні дані в буфері обміну.";
                    lblStatus.ForeColor = Color.DarkRed;
                }

                bool match = clipboardText.Equals(
                    txtHash.Text.Trim(),
                    StringComparison.OrdinalIgnoreCase
                );

                lblStatus.Text = match
                    ? "Хеш відповідає значенню з буфера обміну."
                    : "Хеш НЕ збігається з буфером обміну.";

                lblStatus.ForeColor = match ? Color.DarkGreen : Color.DarkRed;
            } catch (Exception ex)
            {
                lblStatus.Text = "Помилка порівняння хешів.";
                lblStatus.ForeColor = Color.DarkRed;
            }
        }

        private void btnBenchmarkAlg_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath) ||
                (!File.Exists(_currentFilePath) && !Directory.Exists(_currentFilePath)))
            {
                lblStatus.Text = "Файл або папку не вибрано.";
                lblStatus.ForeColor = Color.DarkRed;
            }

            try
            {
                var algorithms = new (string Name, IHashStrategy Strategy)[]
                {
            ("MD5", new Md5Strategy()),
            ("SHA-1", new Sha1Strategy()),
            ("SHA-256", new Sha256Strategy()),
            ("SHA-3", new Sha3Strategy()),
            ("CRC32", new Crc32Strategy())
                };

                var results = new List<(string Name, double TimeMilliseconds, int HashLength)>();
                var sb = new StringBuilder();

                bool isDirectory = Directory.Exists(_currentFilePath);

                sb.AppendLine("Тестування алгоритмів хешування:");
                sb.AppendLine(isDirectory
                    ? $"Обʼєкт: папка ({_currentFilePath})\n"
                    : $"Обʼєкт: файл ({_currentFilePath})\n");

                foreach (var alg in algorithms)
                {
                    try
                    {
                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        int totalHashLength = 0;

                        if (isDirectory)
                        {
                            var files = Directory.GetFiles(
                                _currentFilePath, "*", SearchOption.AllDirectories);

                            if (files.Length == 0)
                                throw new InvalidOperationException("Папка не містить файлів.");

                            foreach (var file in files)
                            {
                                string hash = alg.Strategy.ComputeHash(file);
                                totalHashLength += hash.Length;
                            }
                        } else
                        {
                            string hash = alg.Strategy.ComputeHash(_currentFilePath);
                            totalHashLength = hash.Length;
                        }

                        sw.Stop();

                        double timeMs = sw.Elapsed.TotalMilliseconds;

                        results.Add((alg.Name, timeMs, totalHashLength));

                        sb.AppendLine($"{alg.Name}");
                        sb.AppendLine($"  Час: {timeMs:F4} мс");
                        sb.AppendLine($"  Загальна довжина хешів: {totalHashLength} символів\n");
                    } catch (Exception ex)
                    {
                        sb.AppendLine($"{alg.Name}");
                        sb.AppendLine("  Не вдалось обчислити хеш");
                        sb.AppendLine($"  Деталі: {ex.Message}\n");
                    }
                }

                if (results.Count == 0)
                    throw new InvalidOperationException("Не вдалося виконати бенчмарк алгоритмів.");

                double minTime = results.Min(r => r.TimeMilliseconds);

                var fastestAlgorithms = results
                    .Where(r => Math.Abs(r.TimeMilliseconds - minTime) < 0.01)
                    .Select(r => r.Name)
                    .ToList();

                string title = fastestAlgorithms.Count > 1
                    ? "Найшвидші алгоритми"
                    : "Найшвидший алгоритм";

                sb.AppendLine($"{title}: {string.Join(", ", fastestAlgorithms)}");
                sb.AppendLine();
                sb.AppendLine("Бажаєте автоматично переключитися на найшвидший алгоритм?");

                var dialogResult = MessageBox.Show(
                    sb.ToString(),
                    "Порівняння алгоритмів",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (dialogResult == DialogResult.Yes && fastestAlgorithms.Count > 0)
                {
                    cmbAlgorithm.SelectedItem = fastestAlgorithms[0];
                }

                lblStatus.Text = "Бенчмарк алгоритмів успішно виконано.";
                lblStatus.ForeColor = Color.DarkGreen;
            } catch (Exception ex)
            {
                lblStatus.Text = "Не вдалось провести бенчмарк алгоритмів.";
                lblStatus.ForeColor = Color.DarkRed;
            }
        }

        private void btnSaveReference_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath) ||
                (!File.Exists(_currentFilePath) && !Directory.Exists(_currentFilePath)))
            {
                lblStatus.Text = "Файл або папку не вибрано.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            try
            {
                SetStrategyFromCombo();

                if (File.Exists(_currentFilePath))
                {
                    _currentHash = _hashContext.ComputeHash(_currentFilePath);
                    txtHash.Text = _currentHash;

                    var reference = new ReferenceHash
                    {
                        FilePath = _currentFilePath,
                        Algorithm = _currentAlgorithm,
                        Hash = _currentHash,
                        CreatedAt = DateTime.Now
                    };

                    _referenceStorage.SaveReference(reference);

                    lblStatus.Text = "Еталон збережено.";
                    lblStatus.ForeColor = Color.DarkGreen;

                    UpdateFileInfo();
                    return;
                }

                var files = Directory.GetFiles(_currentFilePath, "*", SearchOption.AllDirectories);
                if (files.Length == 0)
                    throw new InvalidOperationException("Папка не містить файлів.");

                int saved = 0;
                int failed = 0;

                foreach (var file in files)
                {
                    try
                    {
                        string hash = _hashContext.ComputeHash(file);

                        var reference = new ReferenceHash
                        {
                            FilePath = file,                
                            Algorithm = _currentAlgorithm,
                            Hash = hash,
                            CreatedAt = DateTime.Now
                        };

                        _referenceStorage.SaveReference(reference);
                        saved++;
                    } catch
                    {
                        failed++;
                    }
                }

                lblStatus.Text = failed == 0
                    ? $"Еталони збережено для папки."
                    : $"Еталони збережено частково ({saved} ok, {failed} помилок).";

                lblStatus.ForeColor = failed == 0 ? Color.DarkGreen : Color.DarkOrange;
                txtHash.Text = "";

                UpdateFileInfo();
            } catch (Exception ex)
            {
                lblStatus.Text = "Помилка збереження еталону.";
                lblStatus.ForeColor = Color.DarkRed;
            }
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath) ||
                (!File.Exists(_currentFilePath) && !Directory.Exists(_currentFilePath)))
            {
                lblStatus.Text = "Файл або папку не знайдено.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            try
            {
                SetStrategyFromCombo();

                bool isDirectory = Directory.Exists(_currentFilePath);
                bool allMatch = true;

                if (isDirectory)
                {
                    var files = Directory.GetFiles(
                        _currentFilePath, "*", SearchOption.AllDirectories);

                    if (files.Length == 0)
                        throw new InvalidOperationException("Папка не містить файлів.");

                    foreach (var file in files)
                    {
                        var reference = _referenceStorage.GetReference(file, _currentAlgorithm);
                        if (reference == null)
                        {
                            lblStatus.Text = $"Еталон не знайдено для файлу:{file}";
                            lblStatus.ForeColor = Color.DarkRed;
                            allMatch = false;
                            continue;
                        }

                        string currentHash = _hashContext.ComputeHash(file);

                        var result = _verificationService.CreateResult(
                            file, _currentAlgorithm, currentHash, reference);

                        _historyStorage.SaveResult(result);

                        if (!result.Match)
                            allMatch = false;
                    }

                    lblStatus.Text = allMatch
                        ? "Папка автентична."
                        : "Папку було змінено!";

                    lblStatus.ForeColor = allMatch ? Color.DarkGreen : Color.DarkRed;
                } else
                {
                    var reference = _referenceStorage.GetReference(
                        _currentFilePath, _currentAlgorithm);

                    if (reference == null)
                    {
                        lblStatus.Text = "Еталон не знайдено.";
                        lblStatus.ForeColor = Color.DarkRed;
                        return;
                    }

                    _currentHash = _hashContext.ComputeHash(_currentFilePath);
                    txtHash.Text = _currentHash;

                    var result = _verificationService.CreateResult(
                        _currentFilePath, _currentAlgorithm, _currentHash, reference);

                    _historyStorage.SaveResult(result);

                    lblStatus.Text = result.Match
                        ? "Файл автентичний."
                        : "Файл змінено!";

                    lblStatus.ForeColor = result.Match ? Color.DarkGreen : Color.DarkRed;
                }

                UpdateFileInfo();
            } catch (Exception ex)
            {
                lblStatus.Text = "Виникла помилка під час перевірки цілісності.";
                lblStatus.ForeColor = Color.DarkRed;
            }
        }

        private void btnUpdateReference_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath) ||
                (!File.Exists(_currentFilePath) && !Directory.Exists(_currentFilePath)))
            {
                lblStatus.Text = "Файл або папку не вибрано.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            try
            {
                SetStrategyFromCombo();

                if (File.Exists(_currentFilePath))
                {
                    _currentHash = _hashContext.ComputeHash(_currentFilePath);
                    txtHash.Text = _currentHash;

                    var reference = new ReferenceHash
                    {
                        FilePath = _currentFilePath,
                        Algorithm = _currentAlgorithm,
                        Hash = _currentHash,
                        CreatedAt = DateTime.Now
                    };

                    _referenceStorage.SaveReference(reference);

                    lblStatus.Text = "Еталон файлу оновлено.";
                    lblStatus.ForeColor = Color.DarkGreen;

                    UpdateFileInfo();
                    return;
                }

                var files = Directory.GetFiles(
                    _currentFilePath, "*", SearchOption.AllDirectories);

                if (files.Length == 0)
                    throw new InvalidOperationException("Папка не містить файлів.");

                int updated = 0;
                int failed = 0;

                foreach (var file in files)
                {
                    try
                    {
                        string hash = _hashContext.ComputeHash(file);

                        var reference = new ReferenceHash
                        {
                            FilePath = file,                
                            Algorithm = _currentAlgorithm,
                            Hash = hash,
                            CreatedAt = DateTime.Now
                        };

                        _referenceStorage.SaveReference(reference);
                        updated++;
                    } catch
                    {
                        failed++;
                    }
                }

                lblStatus.Text = failed == 0
                    ? $"Еталони папки оновлено."
                    : $"Еталони оновлено частково ({updated} ok, {failed} помилок).";

                lblStatus.ForeColor = failed == 0 ? Color.DarkGreen : Color.DarkOrange;

                txtHash.Text = ""; 

                UpdateFileInfo();
            } catch (Exception ex)
            {
                lblStatus.Text = "Помилка оновлення еталону.";
                lblStatus.ForeColor = Color.DarkRed;
            }
        }

        private void btnCreateReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentFilePath))
            {
                MessageBox.Show(
                    "Спочатку виберіть файл або папку.",
                    "Звіт",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblStatus.Text = "Файл не вибрано.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            if (Directory.Exists(_currentFilePath))
            {
                if (string.IsNullOrEmpty(_currentHash))
                {
                    MessageBox.Show(
                        "Спочатку обчисліть хеш папки.",
                        "Звіт",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    lblStatus.Text = "Папку не вибрано.";
                    lblStatus.ForeColor = Color.DarkRed;
                    return;
                }

                var folderReport = _reportGenerator.GenerateFolderReport(
                    _currentFilePath,
                    _currentAlgorithm,
                    _currentHash,
                    _hashContext);

                MessageBox.Show(
                    $"JSON-звіт успішно створено:\n{folderReport.FilePath}",
                    "Звіт створено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            var all = _historyStorage.GetAll();

            var last = all.LastOrDefault(r =>
                r.FilePath == _currentFilePath &&
                r.Algorithm == _currentAlgorithm);

            if (last == null)
            {
                lblStatus.Text = "Не виконана перевірка файлу або папки.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            var fileReport = _reportGenerator.GenerateReport(last);

            MessageBox.Show(
                $"JSON-звіт успішно створено:\n{fileReport.FilePath}",
                "Звіт створено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            new HistoryForm().ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
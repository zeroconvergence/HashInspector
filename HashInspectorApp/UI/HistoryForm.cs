using HashInspectorApp.Models;
using HashInspectorApp.Services;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace HashInspectorApp.UI
{
    public class HistoryForm : Form
    {
        private readonly HistoryStorage _historyStorage = new HistoryStorage();

        private DataGridView grid;
        private TextBox txtSearch;
        private ComboBox cmbAlgorithmFilter;
        private Button btnClear;

        private Button btnImport;
        private Button btnExport;

        private Panel headerPanel;
        private Panel topPanel;
        private Panel bottomPanel;
        private Panel emptyPanel;

        private Label lblSummary;

        public HistoryForm()
        {
            Text = "Журнал перевірок";
            Size = new Size(1100, 600);
            StartPosition = FormStartPosition.CenterScreen;

            InitializeControls();
            LoadData();
        }

        private void StyleButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Color.Silver;
            b.BackColor = Color.White;
            b.Font = new Font("Segoe UI", 9F);
            b.Height = 26;
        }

        private void InitializeControls()
        {
            // ===== HEADER (COLUMN TITLES) =====
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.Gainsboro
            };

            int x = 0;
            AddHeader("Файл", 250, ref x);
            AddHeader("Результат", 70, ref x);
            AddHeader("Дата перевірки", 120, ref x);
            AddHeader("Алгоритм", 90, ref x);
            AddHeader("Поточний хеш", 260, ref x);
            AddHeader("Еталонний хеш", 260, ref x);

            // ===== TOP PANEL (FILTERS) =====
            topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.WhiteSmoke
            };

            var lblSearch = new Label
            {
                Text = "Пошук:",
                Location = new Point(15, 17),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };
            topPanel.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(70, 13),
                Width = 200,
                Font = new Font("Segoe UI", 9F)
            };
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            topPanel.Controls.Add(txtSearch);

            topPanel.Controls.Add(new Label
            {
                Text = "Алгоритм:",
                Location = new Point(290, 17),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            });

            cmbAlgorithmFilter = new ComboBox
            {
                Location = new Point(360, 13),
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            cmbAlgorithmFilter.Items.AddRange(new[] { "Усі", "SHA-256", "SHA-1", "MD5", "CRC-32" });
            cmbAlgorithmFilter.SelectedIndex = 0;
            cmbAlgorithmFilter.SelectedIndexChanged += (s, e) => ApplyFilters();
            topPanel.Controls.Add(cmbAlgorithmFilter);

            btnClear = new Button
            {
                Text = "Очистити журнал",
                Location = new Point(500, 12),
                Size = new Size(140, 26)
            };
            StyleButton(btnClear);
            btnClear.Click += BtnClear_Click;
            topPanel.Controls.Add(btnClear);

            btnExport = new Button
            {
                Text = "Експорт журналу",
                Location = new Point(650, 12),
                Size = new Size(140, 26)
            };
            StyleButton(btnExport);
            btnExport.Click += BtnExport_Click;
            topPanel.Controls.Add(btnExport);

            btnImport = new Button
            {
                Text = "Імпорт журналу",
                Location = new Point(800, 12),
                Size = new Size(140, 26)
            };
            StyleButton(btnImport);
            btnImport.Click += BtnImport_Click;
            topPanel.Controls.Add(btnImport);

            // ===== GRID =====
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                ColumnHeadersVisible = false,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            // ----- COLUMNS -----
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FilePath",
                MinimumWidth = 200,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                Width = 70,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "VerificationDate",
                Width = 120,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Algorithm",
                Width = 90,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CurrentHash",
                MinimumWidth = 220,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Consolas", 8F),
                    ForeColor = Color.DimGray
                }
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReferenceHash",
                MinimumWidth = 220,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Consolas", 8F),
                    ForeColor = Color.DimGray
                }
            });

            // ===== BOTTOM PANEL =====
            bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                BackColor = Color.WhiteSmoke
            };

            lblSummary = new Label
            {
                Text = "Показано записів: 0",
                Location = new Point(10, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };
            bottomPanel.Controls.Add(lblSummary);

            Controls.Add(bottomPanel);
            Controls.Add(grid);        
            Controls.Add(headerPanel);
            Controls.Add(topPanel);

            grid.ColumnWidthChanged += Grid_ColumnWidthChanged;
            grid.SizeChanged += Grid_SizeChanged;
        }

        private void AddHeader(string text, int width, ref int x)
        {
            int leftPadding = 0;

            switch (text)
            {
                case "Результат":
                leftPadding = 7;
                break;

                case "Дата перевірки":
                leftPadding = 18;
                break;

                case "Алгоритм":
                leftPadding = 10;
                break;
            }

            var lbl = new Label
            {
                Text = text,
                Width = width,
                Height = headerPanel.Height,
                Location = new Point(x, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(leftPadding, 0, 0, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            headerPanel.Controls.Add(lbl);
            x += width;
        }

        // ---------------- DATA ----------------
        private void LoadData()
        {
            var history = _historyStorage.GetAll();

            if (history.Count == 0)
            {
                ShowEmpty("Журнал перевірок порожній.");
                return;
            }

            HideEmpty();
            grid.DataSource = history;
            UpdateSummary();
        }

        private void ApplyFilters()
        {
            var all = _historyStorage.GetAll();

            string search = txtSearch.Text.Trim().ToLower();
            string algo = cmbAlgorithmFilter.SelectedItem.ToString();

            var filtered = all.Where(h =>
                (string.IsNullOrEmpty(search) ||
                 h.FilePath.ToLower().Contains(search) ||
                 h.CurrentHash.ToLower().Contains(search)) &&
                (algo == "Усі" || h.Algorithm == algo)
            ).ToList();

            if (filtered.Count == 0)
            {
                ShowEmpty("Немає записів за заданими фільтрами.");
                return;
            }

            HideEmpty();
            grid.DataSource = filtered;
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            if (grid.DataSource is System.Collections.ICollection col)
                lblSummary.Text = $"Показано записів: {col.Count}";
        }

        private void ShowEmpty(string text)
        {
            grid.Visible = false;

            emptyPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke
            };

            emptyPanel.Controls.Add(new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray
            });

            Controls.Add(emptyPanel);
            emptyPanel.BringToFront();
        }

        private void HideEmpty()
        {
            if (emptyPanel != null)
            {
                Controls.Remove(emptyPanel);
                emptyPanel.Dispose();
                emptyPanel = null;
            }

            grid.Visible = true;
        }

        // ---------------- CLEAR ----------------
        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистити весь журнал?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _historyStorage.Clear();
                LoadData();
            }
        }

        // ---------------- IMPORT / EXPORT ----------------
        private void BtnExport_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                FileName = "history_export.json"
            })
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                var data = _historyStorage.GetAll();

                File.WriteAllText(
                    dlg.FileName,
                    JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true })
                );

                MessageBox.Show("Журнал успішно експортовано.");
            }
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json"
            })
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                var json = File.ReadAllText(dlg.FileName);

                var imported = JsonSerializer.Deserialize<System.Collections.Generic.List<VerificationResult>>(json);
                if (imported == null)
                {
                    MessageBox.Show("Не вдалося імпортувати журнал.");
                    return;
                }

                foreach (var item in imported)
                    _historyStorage.SaveResult(item);

                LoadData();
                MessageBox.Show("Журнал успішно імпортовано.");
            }
        }

        private void Grid_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
        {
            SyncHeaderWidths();
        }

        private void Grid_SizeChanged(object sender, EventArgs e)
        {
            SyncHeaderWidths();
        }

        private void SyncHeaderWidths()
        {
            if (headerPanel.Controls.Count != grid.Columns.Count)
                return;

            int x = 0;

            for (int i = 0; i < grid.Columns.Count; i++)
            {
                var column = grid.Columns[i];
                var header = headerPanel.Controls[i] as Label;

                if (header == null)
                    continue;

                header.Width = column.Width;
                header.Location = new Point(x, 0);
                x += column.Width;
            }
        }
    }
}
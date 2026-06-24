using System.Drawing;
using System.Windows.Forms;

namespace HashInspectorApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblFileSize;
        private System.Windows.Forms.Label lblFileDate;
        private System.Windows.Forms.Label lblReferenceStatus;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblFile = new System.Windows.Forms.Label();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.fileInfoPanel = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblFileName = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblFileSize = new System.Windows.Forms.Label();
            this.lblFileDate = new System.Windows.Forms.Label();
            this.lblReferenceStatus = new System.Windows.Forms.Label();
            this.lblAlg = new System.Windows.Forms.Label();
            this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
            this.btnCompute = new System.Windows.Forms.Button();
            this.btnCopyHash = new System.Windows.Forms.Button();
            this.btnCompareClipboard = new System.Windows.Forms.Button();
            this.btnBenchmarkAlg = new System.Windows.Forms.Button();
            this.lblHash = new System.Windows.Forms.Label();
            this.txtHash = new System.Windows.Forms.TextBox();
            this.btnSaveReference = new System.Windows.Forms.Button();
            this.btnVerify = new System.Windows.Forms.Button();
            this.btnUpdateReference = new System.Windows.Forms.Button();
            this.btnCreateReport = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.fileInfoPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFile
            // 
            this.lblFile.AutoSize = true;
            this.lblFile.Location = new System.Drawing.Point(12, 12);
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(39, 13);
            this.lblFile.TabIndex = 0;
            this.lblFile.Text = "Файл:";
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(53, 9);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.ReadOnly = true;
            this.txtFilePath.Size = new System.Drawing.Size(515, 20);
            this.txtFilePath.TabIndex = 1;
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.White;
            this.btnBrowse.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Location = new System.Drawing.Point(574, 9);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(138, 21);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "Вибрати...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(13, 32);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(44, 13);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Статус:";
            // 
            // fileInfoPanel
            // 
            this.fileInfoPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.fileInfoPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fileInfoPanel.Controls.Add(this.lblCount);
            this.fileInfoPanel.Controls.Add(this.lblFileName);
            this.fileInfoPanel.Controls.Add(this.lblType);
            this.fileInfoPanel.Controls.Add(this.lblFileSize);
            this.fileInfoPanel.Controls.Add(this.lblFileDate);
            this.fileInfoPanel.Controls.Add(this.lblReferenceStatus);
            this.fileInfoPanel.Location = new System.Drawing.Point(15, 79);
            this.fileInfoPanel.Name = "fileInfoPanel";
            this.fileInfoPanel.Size = new System.Drawing.Size(697, 115);
            this.fileInfoPanel.TabIndex = 4;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(10, 93);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(56, 13);
            this.lblCount.TabIndex = 4;
            this.lblCount.Text = "Файлів: —";
            // 
            // lblFileName
            // 
            this.lblFileName.AutoSize = true;
            this.lblFileName.Location = new System.Drawing.Point(10, 10);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(51, 13);
            this.lblFileName.TabIndex = 0;
            this.lblFileName.Text = "Назва: —";
            // 
            // lblType
            // 
            this.lblType.Location = new System.Drawing.Point(0, 0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(100, 23);
            this.lblType.TabIndex = 1;
            // 
            // lblFileSize
            // 
            this.lblFileSize.AutoSize = true;
            this.lblFileSize.Location = new System.Drawing.Point(10, 30);
            this.lblFileSize.Name = "lblFileSize";
            this.lblFileSize.Size = new System.Drawing.Size(54, 13);
            this.lblFileSize.TabIndex = 1;
            this.lblFileSize.Text = "Розмір: —";
            // 
            // lblFileDate
            // 
            this.lblFileDate.AutoSize = true;
            this.lblFileDate.Location = new System.Drawing.Point(10, 50);
            this.lblFileDate.Name = "lblFileDate";
            this.lblFileDate.Size = new System.Drawing.Size(76, 13);
            this.lblFileDate.TabIndex = 2;
            this.lblFileDate.Text = "Дата зміни: —";
            // 
            // lblReferenceStatus
            // 
            this.lblReferenceStatus.AutoSize = true;
            this.lblReferenceStatus.Location = new System.Drawing.Point(10, 70);
            this.lblReferenceStatus.Name = "lblReferenceStatus";
            this.lblReferenceStatus.Size = new System.Drawing.Size(55, 13);
            this.lblReferenceStatus.TabIndex = 3;
            this.lblReferenceStatus.Text = "Еталон: —";
            // 
            // lblAlg
            // 
            this.lblAlg.AutoSize = true;
            this.lblAlg.Location = new System.Drawing.Point(16, 205);
            this.lblAlg.Name = "lblAlg";
            this.lblAlg.Size = new System.Drawing.Size(62, 13);
            this.lblAlg.TabIndex = 5;
            this.lblAlg.Text = "Алгоритми";
            // 
            // cmbAlgorithm
            // 
            this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithm.FormattingEnabled = true;
            this.cmbAlgorithm.Location = new System.Drawing.Point(80, 200);
            this.cmbAlgorithm.Name = "cmbAlgorithm";
            this.cmbAlgorithm.Size = new System.Drawing.Size(105, 21);
            this.cmbAlgorithm.TabIndex = 6;
            // 
            // btnCompute
            // 
            this.btnCompute.BackColor = System.Drawing.Color.White;
            this.btnCompute.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCompute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompute.Location = new System.Drawing.Point(191, 200);
            this.btnCompute.Name = "btnCompute";
            this.btnCompute.Size = new System.Drawing.Size(119, 23);
            this.btnCompute.TabIndex = 7;
            this.btnCompute.Text = "Обчислити хеш";
            this.btnCompute.UseVisualStyleBackColor = true;
            this.btnCompute.Click += new System.EventHandler(this.btnCompute_Click);
            // 
            // btnCopyHash
            // 
            this.btnCopyHash.BackColor = System.Drawing.Color.White;
            this.btnCopyHash.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCopyHash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyHash.Location = new System.Drawing.Point(316, 200);
            this.btnCopyHash.Name = "btnCopyHash";
            this.btnCopyHash.Size = new System.Drawing.Size(109, 23);
            this.btnCopyHash.TabIndex = 8;
            this.btnCopyHash.Text = "Копіювати хеш";
            this.btnCopyHash.UseVisualStyleBackColor = true;
            this.btnCopyHash.Click += new System.EventHandler(this.btnCopyHash_Click);
            // 
            // btnCompareClipboard
            // 
            this.btnCompareClipboard.BackColor = System.Drawing.Color.White;
            this.btnCompareClipboard.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCompareClipboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompareClipboard.Location = new System.Drawing.Point(431, 200);
            this.btnCompareClipboard.Name = "btnCompareClipboard";
            this.btnCompareClipboard.Size = new System.Drawing.Size(126, 24);
            this.btnCompareClipboard.TabIndex = 9;
            this.btnCompareClipboard.Text = "Порівняти з буфером";
            this.btnCompareClipboard.UseVisualStyleBackColor = true;
            this.btnCompareClipboard.Click += new System.EventHandler(this.btnCompareClipboard_Click);
            // 
            // btnBenchmarkAlg
            // 
            this.btnBenchmarkAlg.BackColor = System.Drawing.Color.White;
            this.btnBenchmarkAlg.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnBenchmarkAlg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBenchmarkAlg.Location = new System.Drawing.Point(563, 201);
            this.btnBenchmarkAlg.Name = "btnBenchmarkAlg";
            this.btnBenchmarkAlg.Size = new System.Drawing.Size(150, 23);
            this.btnBenchmarkAlg.TabIndex = 17;
            this.btnBenchmarkAlg.Text = "Тестувати алгоритми";
            this.btnBenchmarkAlg.UseVisualStyleBackColor = true;
            this.btnBenchmarkAlg.Click += new System.EventHandler(this.btnBenchmarkAlg_Click);
            // 
            // lblHash
            // 
            this.lblHash.AutoSize = true;
            this.lblHash.Location = new System.Drawing.Point(16, 233);
            this.lblHash.Name = "lblHash";
            this.lblHash.Size = new System.Drawing.Size(31, 13);
            this.lblHash.TabIndex = 10;
            this.lblHash.Text = "Хеш:";
            // 
            // txtHash
            // 
            this.txtHash.Location = new System.Drawing.Point(53, 230);
            this.txtHash.Name = "txtHash";
            this.txtHash.ReadOnly = true;
            this.txtHash.Size = new System.Drawing.Size(660, 20);
            this.txtHash.TabIndex = 11;
            // 
            // btnSaveReference
            // 
            this.btnSaveReference.BackColor = System.Drawing.Color.White;
            this.btnSaveReference.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSaveReference.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveReference.Location = new System.Drawing.Point(15, 256);
            this.btnSaveReference.Name = "btnSaveReference";
            this.btnSaveReference.Size = new System.Drawing.Size(132, 23);
            this.btnSaveReference.TabIndex = 12;
            this.btnSaveReference.Text = "Зберегти еталон";
            this.btnSaveReference.UseVisualStyleBackColor = false;
            this.btnSaveReference.Click += new System.EventHandler(this.btnSaveReference_Click);
            // 
            // btnVerify
            // 
            this.btnVerify.BackColor = System.Drawing.Color.White;
            this.btnVerify.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnVerify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerify.Location = new System.Drawing.Point(153, 256);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(125, 23);
            this.btnVerify.TabIndex = 13;
            this.btnVerify.Text = "Перевірити файл";
            this.btnVerify.UseVisualStyleBackColor = true;
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click);
            // 
            // btnUpdateReference
            // 
            this.btnUpdateReference.BackColor = System.Drawing.Color.White;
            this.btnUpdateReference.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnUpdateReference.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateReference.Location = new System.Drawing.Point(284, 256);
            this.btnUpdateReference.Name = "btnUpdateReference";
            this.btnUpdateReference.Size = new System.Drawing.Size(121, 23);
            this.btnUpdateReference.TabIndex = 14;
            this.btnUpdateReference.Text = "Оновити еталон";
            this.btnUpdateReference.UseVisualStyleBackColor = true;
            this.btnUpdateReference.Click += new System.EventHandler(this.btnUpdateReference_Click);
            // 
            // btnCreateReport
            // 
            this.btnCreateReport.BackColor = System.Drawing.Color.White;
            this.btnCreateReport.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCreateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateReport.Location = new System.Drawing.Point(411, 256);
            this.btnCreateReport.Name = "btnCreateReport";
            this.btnCreateReport.Size = new System.Drawing.Size(127, 23);
            this.btnCreateReport.TabIndex = 15;
            this.btnCreateReport.Text = "Експорт у JSON";
            this.btnCreateReport.UseVisualStyleBackColor = true;
            this.btnCreateReport.Click += new System.EventHandler(this.btnCreateReport_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.White;
            this.btnHistory.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Location = new System.Drawing.Point(544, 256);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(169, 23);
            this.btnHistory.TabIndex = 16;
            this.btnHistory.Text = "Журнал";
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(15, 50);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(696, 23);
            this.progressBar1.TabIndex = 18;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 286);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnBenchmarkAlg);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnCreateReport);
            this.Controls.Add(this.btnUpdateReference);
            this.Controls.Add(this.btnVerify);
            this.Controls.Add(this.btnSaveReference);
            this.Controls.Add(this.txtHash);
            this.Controls.Add(this.lblHash);
            this.Controls.Add(this.btnCompareClipboard);
            this.Controls.Add(this.btnCopyHash);
            this.Controls.Add(this.btnCompute);
            this.Controls.Add(this.cmbAlgorithm);
            this.Controls.Add(this.lblAlg);
            this.Controls.Add(this.fileInfoPanel);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.lblFile);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "HashInspector";
            this.fileInfoPanel.ResumeLayout(false);
            this.fileInfoPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel fileInfoPanel;
        private System.Windows.Forms.Label lblAlg;
        private System.Windows.Forms.ComboBox cmbAlgorithm;
        private System.Windows.Forms.Button btnCompute;
        private System.Windows.Forms.Button btnCopyHash;
        private System.Windows.Forms.Button btnCompareClipboard;
        private System.Windows.Forms.Button btnBenchmarkAlg;
        private System.Windows.Forms.Label lblHash;
        private System.Windows.Forms.Button btnSaveReference;
        private System.Windows.Forms.Button btnVerify;
        private System.Windows.Forms.Button btnUpdateReference;
        private System.Windows.Forms.Button btnCreateReport;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.TextBox txtHash;

        private void StyleButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Color.Silver;
            b.BackColor = Color.White;
            b.Font = new Font("Segoe UI", 9F);
            b.Height = 28;
        }

        private Button CreateActionButton(string text)
        {
            var b = new Button();
            b.Text = text;
            b.Size = new Size(140, 28);
            StyleButton(b);
            return b;
        }

        private ProgressBar progressBar1;
        private Label lblCount;
    }
}


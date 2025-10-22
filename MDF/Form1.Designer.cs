namespace MDF
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            button2 = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            button4 = new Button();
            label3 = new Label();
            numericUpDown1 = new NumericUpDown();
            label2 = new Label();
            label4 = new Label();
            label6 = new Label();
            groupBox1 = new GroupBox();
            label5 = new Label();
            groupBoxOptions = new GroupBox();
            numericCaptionFontSize = new NumericUpDown();
            labelFontSize = new Label();
            numericCaptionMaxChars = new NumericUpDown();
            labelMaxChars = new Label();
            checkBoxAddMusic = new CheckBox();
            checkBoxUltrasound = new CheckBox();
            checkBoxMirror = new CheckBox();
            checkBoxCaptions = new CheckBox();
            comboBoxiPhone = new ComboBox();
            comboBoxCity = new ComboBox();
            labeliPhone = new Label();
            labelCity = new Label();
            checkBox1 = new CheckBox();
            textBox2 = new TextBox();
            buttonDownloadMusic = new Button();
            textBoxLogs = new RichTextBox();
            progressBar1 = new ProgressBar();
            labelProgress = new Label();
            btnDownloadTiktok = new Button();
            btnStopBatch = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBox1.SuspendLayout();
            groupBoxOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericCaptionFontSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericCaptionMaxChars).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Highlight;
            button1.Font = new Font("Microsoft YaHei", 11F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(550, 25);
            button1.Name = "button1";
            button1.Size = new Size(180, 45);
            button1.TabIndex = 0;
            button1.Text = "Choisir Media";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.Highlight;
            button2.Font = new Font("Microsoft YaHei", 11F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(550, 80);
            button2.Name = "button2";
            button2.Size = new Size(180, 55);
            button2.TabIndex = 1;
            button2.Text = "Changer Metadata";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(45, 38);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(480, 22);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 438);
            label1.Name = "label1";
            label1.Size = new Size(0, 16);
            label1.TabIndex = 3;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 128, 0);
            button4.Font = new Font("Microsoft YaHei", 12F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(550, 150);
            button4.Name = "button4";
            button4.Size = new Size(180, 70);
            button4.TabIndex = 5;
            button4.Text = "📁 Choisir Dossier\r\n(Batch)";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei", 8.25F, FontStyle.Bold);
            label3.Location = new Point(100, 155);
            label3.Name = "label3";
            label3.Size = new Size(304, 16);
            label3.TabIndex = 7;
            label3.Text = "Sélectionner le dossier d'entrée puis le dossier de sortie";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(270, 180);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(100, 22);
            numericUpDown1.TabIndex = 8;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(140, 182);
            label2.Name = "label2";
            label2.Size = new Size(124, 16);
            label2.TabIndex = 9;
            label2.Text = "Nombre de comptes :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei", 8.25F, FontStyle.Bold);
            label4.Location = new Point(110, 205);
            label4.Name = "label4";
            label4.Size = new Size(324, 16);
            label4.TabIndex = 10;
            label4.Text = "⚠ Créer dossier \"music\" avec fichiers audio + captions.txt";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            label6.Location = new Point(20, 135);
            label6.Name = "label6";
            label6.Size = new Size(200, 19);
            label6.TabIndex = 12;
            label6.Text = "🗂️ Traitement par dossier :";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(numericUpDown1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(750, 230);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Traitement Média";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            label5.Location = new Point(20, 15);
            label5.Name = "label5";
            label5.Size = new Size(159, 19);
            label5.TabIndex = 13;
            label5.Text = "📄 Fichier individuel :";
            // 
            // groupBoxOptions
            // 
            groupBoxOptions.Controls.Add(numericCaptionFontSize);
            groupBoxOptions.Controls.Add(labelFontSize);
            groupBoxOptions.Controls.Add(numericCaptionMaxChars);
            groupBoxOptions.Controls.Add(labelMaxChars);
            groupBoxOptions.Controls.Add(checkBoxAddMusic);
            groupBoxOptions.Controls.Add(checkBoxUltrasound);
            groupBoxOptions.Controls.Add(checkBoxMirror);
            groupBoxOptions.Controls.Add(checkBoxCaptions);
            groupBoxOptions.Controls.Add(comboBoxiPhone);
            groupBoxOptions.Controls.Add(comboBoxCity);
            groupBoxOptions.Controls.Add(labeliPhone);
            groupBoxOptions.Controls.Add(labelCity);
            groupBoxOptions.Location = new Point(12, 248);
            groupBoxOptions.Name = "groupBoxOptions";
            groupBoxOptions.Size = new Size(750, 140);
            groupBoxOptions.TabIndex = 14;
            groupBoxOptions.TabStop = false;
            groupBoxOptions.Text = "⚙️ Options de traitement";
            // 
            // numericCaptionFontSize
            // 
            numericCaptionFontSize.Location = new Point(630, 80);
            numericCaptionFontSize.Maximum = new decimal(new int[] { 72, 0, 0, 0 });
            numericCaptionFontSize.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            numericCaptionFontSize.Name = "numericCaptionFontSize";
            numericCaptionFontSize.Size = new Size(80, 22);
            numericCaptionFontSize.TabIndex = 11;
            numericCaptionFontSize.Value = new decimal(new int[] { 36, 0, 0, 0 });
            // 
            // labelFontSize
            // 
            labelFontSize.AutoSize = true;
            labelFontSize.Location = new Point(485, 82);
            labelFontSize.Name = "labelFontSize";
            labelFontSize.Size = new Size(144, 16);
            labelFontSize.TabIndex = 10;
            labelFontSize.Text = "Taille police caption (px) :";
            // 
            // numericCaptionMaxChars
            // 
            numericCaptionMaxChars.Location = new Point(630, 50);
            numericCaptionMaxChars.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numericCaptionMaxChars.Name = "numericCaptionMaxChars";
            numericCaptionMaxChars.Size = new Size(80, 22);
            numericCaptionMaxChars.TabIndex = 9;
            numericCaptionMaxChars.Value = new decimal(new int[] { 36, 0, 0, 0 });
            // 
            // labelMaxChars
            // 
            labelMaxChars.AutoSize = true;
            labelMaxChars.Location = new Point(485, 52);
            labelMaxChars.Name = "labelMaxChars";
            labelMaxChars.Size = new Size(146, 16);
            labelMaxChars.TabIndex = 8;
            labelMaxChars.Text = "Caractères par ligne max :";
            // 
            // checkBoxAddMusic
            // 
            checkBoxAddMusic.AutoSize = true;
            checkBoxAddMusic.Location = new Point(290, 105);
            checkBoxAddMusic.Name = "checkBoxAddMusic";
            checkBoxAddMusic.Size = new Size(83, 20);
            checkBoxAddMusic.TabIndex = 7;
            checkBoxAddMusic.Text = "Add Music";
            checkBoxAddMusic.UseVisualStyleBackColor = true;
            // 
            // checkBoxUltrasound
            // 
            checkBoxUltrasound.AutoSize = true;
            checkBoxUltrasound.Location = new Point(290, 79);
            checkBoxUltrasound.Name = "checkBoxUltrasound";
            checkBoxUltrasound.Size = new Size(92, 20);
            checkBoxUltrasound.TabIndex = 6;
            checkBoxUltrasound.Text = "Ultra Sound";
            checkBoxUltrasound.UseVisualStyleBackColor = true;
            // 
            // checkBoxMirror
            // 
            checkBoxMirror.AutoSize = true;
            checkBoxMirror.Location = new Point(85, 79);
            checkBoxMirror.Name = "checkBoxMirror";
            checkBoxMirror.Size = new Size(75, 20);
            checkBoxMirror.TabIndex = 5;
            checkBoxMirror.Text = "Mirrored";
            checkBoxMirror.UseVisualStyleBackColor = true;
            // 
            // checkBoxCaptions
            // 
            checkBoxCaptions.AutoSize = true;
            checkBoxCaptions.Location = new Point(85, 105);
            checkBoxCaptions.Name = "checkBoxCaptions";
            checkBoxCaptions.Size = new Size(98, 20);
            checkBoxCaptions.TabIndex = 4;
            checkBoxCaptions.Text = "Add Captions";
            checkBoxCaptions.UseVisualStyleBackColor = true;
            // 
            // comboBoxiPhone
            // 
            comboBoxiPhone.FormattingEnabled = true;
            comboBoxiPhone.Location = new Point(290, 35);
            comboBoxiPhone.Name = "comboBoxiPhone";
            comboBoxiPhone.Size = new Size(150, 24);
            comboBoxiPhone.TabIndex = 3;
            // 
            // comboBoxCity
            // 
            comboBoxCity.FormattingEnabled = true;
            comboBoxCity.Location = new Point(85, 35);
            comboBoxCity.Name = "comboBoxCity";
            comboBoxCity.Size = new Size(150, 24);
            comboBoxCity.TabIndex = 2;
            // 
            // labeliPhone
            // 
            labeliPhone.AutoSize = true;
            labeliPhone.Location = new Point(290, 16);
            labeliPhone.Name = "labeliPhone";
            labeliPhone.Size = new Size(87, 16);
            labeliPhone.TabIndex = 1;
            labeliPhone.Text = "Modèle iPhone";
            // 
            // labelCity
            // 
            labelCity.AutoSize = true;
            labelCity.Location = new Point(85, 16);
            labelCity.Name = "labelCity";
            labelCity.Size = new Size(30, 16);
            labelCity.TabIndex = 0;
            labelCity.Text = "Ville";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(16, 565);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(124, 20);
            checkBox1.TabIndex = 15;
            checkBox1.Text = "Envoyer vers drive";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.Visible = false;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(146, 563);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(424, 22);
            textBox2.TabIndex = 16;
            textBox2.Visible = false;
            // 
            // buttonDownloadMusic
            // 
            buttonDownloadMusic.BackColor = Color.Green;
            buttonDownloadMusic.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            buttonDownloadMusic.ForeColor = Color.White;
            buttonDownloadMusic.Location = new Point(562, 400);
            buttonDownloadMusic.Name = "buttonDownloadMusic";
            buttonDownloadMusic.Size = new Size(200, 40);
            buttonDownloadMusic.TabIndex = 17;
            buttonDownloadMusic.Text = "📥 Download Music";
            buttonDownloadMusic.UseVisualStyleBackColor = false;
            buttonDownloadMusic.Click += buttonDownloadMusic_Click;
            // 
            // textBoxLogs
            // 
            textBoxLogs.BackColor = Color.White;
            textBoxLogs.Font = new Font("Consolas", 9F);
            textBoxLogs.ForeColor = Color.Black;
            textBoxLogs.Location = new Point(12, 495);
            textBoxLogs.Name = "textBoxLogs";
            textBoxLogs.ReadOnly = true;
            textBoxLogs.Size = new Size(750, 172);
            textBoxLogs.TabIndex = 18;
            textBoxLogs.Text = "";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(12, 448);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(750, 23);
            progressBar1.TabIndex = 19;
            // 
            // labelProgress
            // 
            labelProgress.AutoSize = true;
            labelProgress.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold);
            labelProgress.Location = new Point(340, 474);
            labelProgress.Name = "labelProgress";
            labelProgress.Size = new Size(0, 17);
            labelProgress.TabIndex = 20;
            // 
            // btnDownloadTiktok
            // 
            btnDownloadTiktok.BackColor = Color.DarkCyan;
            btnDownloadTiktok.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            btnDownloadTiktok.ForeColor = Color.White;
            btnDownloadTiktok.Location = new Point(12, 400);
            btnDownloadTiktok.Name = "btnDownloadTiktok";
            btnDownloadTiktok.Size = new Size(200, 40);
            btnDownloadTiktok.TabIndex = 21;
            btnDownloadTiktok.Text = "📥 Download TikTok";
            btnDownloadTiktok.UseVisualStyleBackColor = false;
            btnDownloadTiktok.Click += btnDownloadTiktok_Click;
            // 
            // btnStopBatch
            // 
            btnStopBatch.BackColor = Color.Red;
            btnStopBatch.Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold);
            btnStopBatch.ForeColor = Color.White;
            btnStopBatch.Location = new Point(287, 400);
            btnStopBatch.Name = "btnStopBatch";
            btnStopBatch.Size = new Size(200, 40);
            btnStopBatch.TabIndex = 22;
            btnStopBatch.Text = "🛑 Stop Batch";
            btnStopBatch.UseVisualStyleBackColor = false;
            btnStopBatch.Enabled = false;  // ✅ Désactivé par défaut
            btnStopBatch.Visible = false;  // ✅ Caché par défaut
            btnStopBatch.Click += btnStopBatch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(774, 679);
            Controls.Add(btnStopBatch);
            Controls.Add(btnDownloadTiktok);
            Controls.Add(labelProgress);
            Controls.Add(progressBar1);
            Controls.Add(textBoxLogs);
            Controls.Add(buttonDownloadMusic);
            Controls.Add(textBox2);
            Controls.Add(checkBox1);
            Controls.Add(groupBoxOptions);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Font = new Font("Microsoft YaHei", 8.25F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Changer Metadata - v2.0";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBoxOptions.ResumeLayout(false);
            groupBoxOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericCaptionFontSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericCaptionMaxChars).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBoxOptions;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.CheckBox checkBoxCaptions;
        private System.Windows.Forms.CheckBox checkBoxMirror;
        private System.Windows.Forms.ComboBox comboBoxCity;
        private System.Windows.Forms.ComboBox comboBoxiPhone;
        private System.Windows.Forms.CheckBox checkBoxUltrasound;
        private System.Windows.Forms.CheckBox checkBoxAddMusic;
        private System.Windows.Forms.Button buttonDownloadMusic;
        private System.Windows.Forms.RichTextBox textBoxLogs;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.Button btnDownloadTiktok;
        private System.Windows.Forms.Button btnStopBatch;
        private System.Windows.Forms.Label labelCity;
        private System.Windows.Forms.Label labeliPhone;
        private System.Windows.Forms.NumericUpDown numericCaptionMaxChars;
        private System.Windows.Forms.Label labelMaxChars;
        private System.Windows.Forms.NumericUpDown numericCaptionFontSize;
        private System.Windows.Forms.Label labelFontSize;
    }
}
namespace VRPO_5
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.betNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.allinbutton = new System.Windows.Forms.Button();
            this.betLabel = new System.Windows.Forms.Label();
            this.AllIntimer = new System.Windows.Forms.Timer(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.scoreMeter = new System.Windows.Forms.Label();
            this.pb1 = new System.Windows.Forms.PictureBox();
            this.pb2 = new System.Windows.Forms.PictureBox();
            this.pb3 = new System.Windows.Forms.PictureBox();
            this.spinButton = new System.Windows.Forms.Button();
            this.messageLabel = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.loadButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.betNumericUpDown)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb3)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // betNumericUpDown
            // 
            this.betNumericUpDown.Location = new System.Drawing.Point(6, 113);
            this.betNumericUpDown.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.betNumericUpDown.Name = "betNumericUpDown";
            this.betNumericUpDown.Size = new System.Drawing.Size(181, 20);
            this.betNumericUpDown.TabIndex = 0;
            this.betNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // allinbutton
            // 
            this.allinbutton.BackColor = System.Drawing.Color.Red;
            this.allinbutton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.allinbutton.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.allinbutton.ForeColor = System.Drawing.Color.Yellow;
            this.allinbutton.Location = new System.Drawing.Point(193, 63);
            this.allinbutton.Name = "allinbutton";
            this.allinbutton.Size = new System.Drawing.Size(176, 70);
            this.allinbutton.TabIndex = 1;
            this.allinbutton.Text = "All-In!";
            this.allinbutton.UseVisualStyleBackColor = false;
            this.allinbutton.Click += new System.EventHandler(this.allinbutton_Click);
            // 
            // betLabel
            // 
            this.betLabel.AutoSize = true;
            this.betLabel.Font = new System.Drawing.Font("Mongolian Baiti", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.betLabel.Location = new System.Drawing.Point(7, 90);
            this.betLabel.Name = "betLabel";
            this.betLabel.Size = new System.Drawing.Size(88, 20);
            this.betLabel.TabIndex = 2;
            this.betLabel.Text = "Your Bet";
            // 
            // AllIntimer
            // 
            this.AllIntimer.Enabled = true;
            this.AllIntimer.Interval = 500;
            this.AllIntimer.Tick += new System.EventHandler(this.AllIntimer_Tick);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Gold;
            this.groupBox1.Controls.Add(this.scoreMeter);
            this.groupBox1.Controls.Add(this.betLabel);
            this.groupBox1.Controls.Add(this.allinbutton);
            this.groupBox1.Controls.Add(this.betNumericUpDown);
            this.groupBox1.Location = new System.Drawing.Point(12, 266);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(375, 144);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // scoreMeter
            // 
            this.scoreMeter.AutoSize = true;
            this.scoreMeter.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.scoreMeter.Location = new System.Drawing.Point(6, 16);
            this.scoreMeter.Name = "scoreMeter";
            this.scoreMeter.Size = new System.Drawing.Size(78, 26);
            this.scoreMeter.TabIndex = 3;
            this.scoreMeter.Text = "Points: ";
            // 
            // pb1
            // 
            this.pb1.ErrorImage = null;
            this.pb1.Location = new System.Drawing.Point(6, 9);
            this.pb1.Name = "pb1";
            this.pb1.Size = new System.Drawing.Size(71, 134);
            this.pb1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb1.TabIndex = 4;
            this.pb1.TabStop = false;
            // 
            // pb2
            // 
            this.pb2.ErrorImage = null;
            this.pb2.Location = new System.Drawing.Point(83, 9);
            this.pb2.Name = "pb2";
            this.pb2.Size = new System.Drawing.Size(71, 134);
            this.pb2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb2.TabIndex = 5;
            this.pb2.TabStop = false;
            // 
            // pb3
            // 
            this.pb3.Location = new System.Drawing.Point(160, 9);
            this.pb3.Name = "pb3";
            this.pb3.Size = new System.Drawing.Size(71, 134);
            this.pb3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb3.TabIndex = 6;
            this.pb3.TabStop = false;
            // 
            // spinButton
            // 
            this.spinButton.BackColor = System.Drawing.Color.Gold;
            this.spinButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.spinButton.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.spinButton.ForeColor = System.Drawing.Color.DarkRed;
            this.spinButton.Location = new System.Drawing.Point(282, 110);
            this.spinButton.Name = "spinButton";
            this.spinButton.Size = new System.Drawing.Size(75, 66);
            this.spinButton.TabIndex = 9;
            this.spinButton.Text = "SPIN!";
            this.spinButton.UseVisualStyleBackColor = false;
            this.spinButton.Click += new System.EventHandler(this.spinButton_Click);
            // 
            // messageLabel
            // 
            this.messageLabel.AutoSize = true;
            this.messageLabel.BackColor = System.Drawing.Color.BurlyWood;
            this.messageLabel.Font = new System.Drawing.Font("Palatino Linotype", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.messageLabel.Location = new System.Drawing.Point(43, 224);
            this.messageLabel.Name = "messageLabel";
            this.messageLabel.Size = new System.Drawing.Size(194, 21);
            this.messageLabel.TabIndex = 10;
            this.messageLabel.Text = "Welcome to The CASINO!";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.DarkViolet;
            this.groupBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.groupBox2.Controls.Add(this.pb2);
            this.groupBox2.Controls.Add(this.pb1);
            this.groupBox2.Controls.Add(this.pb3);
            this.groupBox2.Location = new System.Drawing.Point(39, 59);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(237, 149);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            // 
            // saveButton
            // 
            this.saveButton.BackColor = System.Drawing.Color.DarkOrange;
            this.saveButton.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.saveButton.Location = new System.Drawing.Point(39, 12);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(103, 40);
            this.saveButton.TabIndex = 12;
            this.saveButton.Text = "Save Game";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // loadButton
            // 
            this.loadButton.BackColor = System.Drawing.Color.DarkOrange;
            this.loadButton.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loadButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.loadButton.Location = new System.Drawing.Point(173, 12);
            this.loadButton.Name = "loadButton";
            this.loadButton.Size = new System.Drawing.Size(103, 40);
            this.loadButton.TabIndex = 13;
            this.loadButton.Text = "Load Game";
            this.loadButton.UseVisualStyleBackColor = false;
            this.loadButton.Click += new System.EventHandler(this.loadButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Brown;
            this.ClientSize = new System.Drawing.Size(399, 422);
            this.Controls.Add(this.loadButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.messageLabel);
            this.Controls.Add(this.spinButton);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Casino Game";
            ((System.ComponentModel.ISupportInitialize)(this.betNumericUpDown)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb3)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown betNumericUpDown;
        private System.Windows.Forms.Button allinbutton;
        private System.Windows.Forms.Label betLabel;
        private System.Windows.Forms.Timer AllIntimer;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label scoreMeter;
        private System.Windows.Forms.PictureBox pb1;
        private System.Windows.Forms.PictureBox pb2;
        private System.Windows.Forms.PictureBox pb3;
        private System.Windows.Forms.Button spinButton;
        private System.Windows.Forms.Label messageLabel;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button loadButton;
    }
}


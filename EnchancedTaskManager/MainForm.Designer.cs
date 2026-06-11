namespace EnchancedTaskManager
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.Processes_DataGridView = new System.Windows.Forms.DataGridView();
            this.FindDataByProcessName_Button = new System.Windows.Forms.Button();
            this.KillProcesses_Button = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ClearProcess_Button = new System.Windows.Forms.Button();
            this.ProcessName_TextBox = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ClearUser_Button = new System.Windows.Forms.Button();
            this.UserName_TextBox = new System.Windows.Forms.TextBox();
            this.FindDataByUserName_Button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Processes_DataGridView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Processes_DataGridView
            // 
            this.Processes_DataGridView.AllowUserToAddRows = false;
            this.Processes_DataGridView.AllowUserToDeleteRows = false;
            this.Processes_DataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.Processes_DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Processes_DataGridView.Location = new System.Drawing.Point(12, 12);
            this.Processes_DataGridView.Name = "Processes_DataGridView";
            this.Processes_DataGridView.ReadOnly = true;
            this.Processes_DataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.Processes_DataGridView.Size = new System.Drawing.Size(540, 592);
            this.Processes_DataGridView.TabIndex = 0;
            // 
            // FindDataByProcessName_Button
            // 
            this.FindDataByProcessName_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.FindDataByProcessName_Button.Location = new System.Drawing.Point(162, 16);
            this.FindDataByProcessName_Button.Name = "FindDataByProcessName_Button";
            this.FindDataByProcessName_Button.Size = new System.Drawing.Size(90, 26);
            this.FindDataByProcessName_Button.TabIndex = 1;
            this.FindDataByProcessName_Button.Text = "Find";
            this.FindDataByProcessName_Button.UseVisualStyleBackColor = true;
            this.FindDataByProcessName_Button.Click += new System.EventHandler(this.FindDataByProcessName_Button_Click);
            // 
            // KillProcesses_Button
            // 
            this.KillProcesses_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KillProcesses_Button.Location = new System.Drawing.Point(558, 140);
            this.KillProcesses_Button.Name = "KillProcesses_Button";
            this.KillProcesses_Button.Size = new System.Drawing.Size(306, 33);
            this.KillProcesses_Button.TabIndex = 2;
            this.KillProcesses_Button.Text = "Kill processes";
            this.KillProcesses_Button.UseVisualStyleBackColor = true;
            this.KillProcesses_Button.Click += new System.EventHandler(this.KillProcesses_Button_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ClearProcess_Button);
            this.groupBox1.Controls.Add(this.ProcessName_TextBox);
            this.groupBox1.Controls.Add(this.FindDataByProcessName_Button);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(558, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(306, 58);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Find by process name";
            // 
            // ClearProcess_Button
            // 
            this.ClearProcess_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.ClearProcess_Button.Location = new System.Drawing.Point(257, 16);
            this.ClearProcess_Button.Name = "ClearProcess_Button";
            this.ClearProcess_Button.Size = new System.Drawing.Size(39, 26);
            this.ClearProcess_Button.TabIndex = 2;
            this.ClearProcess_Button.Text = "X";
            this.ClearProcess_Button.UseVisualStyleBackColor = true;
            this.ClearProcess_Button.Click += new System.EventHandler(this.ClearProcess_Button_Click);
            // 
            // ProcessName_TextBox
            // 
            this.ProcessName_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.ProcessName_TextBox.Location = new System.Drawing.Point(7, 20);
            this.ProcessName_TextBox.Name = "ProcessName_TextBox";
            this.ProcessName_TextBox.Size = new System.Drawing.Size(149, 20);
            this.ProcessName_TextBox.TabIndex = 0;
            this.ProcessName_TextBox.Text = "1cv7s";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ClearUser_Button);
            this.groupBox2.Controls.Add(this.UserName_TextBox);
            this.groupBox2.Controls.Add(this.FindDataByUserName_Button);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(558, 76);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(306, 58);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Find by user name";
            // 
            // ClearUser_Button
            // 
            this.ClearUser_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.ClearUser_Button.Location = new System.Drawing.Point(257, 20);
            this.ClearUser_Button.Name = "ClearUser_Button";
            this.ClearUser_Button.Size = new System.Drawing.Size(39, 26);
            this.ClearUser_Button.TabIndex = 3;
            this.ClearUser_Button.Text = "X";
            this.ClearUser_Button.UseVisualStyleBackColor = true;
            this.ClearUser_Button.Click += new System.EventHandler(this.ClearUser_Button_Click);
            // 
            // UserName_TextBox
            // 
            this.UserName_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.UserName_TextBox.Location = new System.Drawing.Point(7, 24);
            this.UserName_TextBox.Name = "UserName_TextBox";
            this.UserName_TextBox.Size = new System.Drawing.Size(149, 20);
            this.UserName_TextBox.TabIndex = 0;
            // 
            // FindDataByUserName_Button
            // 
            this.FindDataByUserName_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.FindDataByUserName_Button.Location = new System.Drawing.Point(162, 20);
            this.FindDataByUserName_Button.Name = "FindDataByUserName_Button";
            this.FindDataByUserName_Button.Size = new System.Drawing.Size(90, 26);
            this.FindDataByUserName_Button.TabIndex = 1;
            this.FindDataByUserName_Button.Text = "Find";
            this.FindDataByUserName_Button.UseVisualStyleBackColor = true;
            this.FindDataByUserName_Button.Click += new System.EventHandler(this.FindDataByUserName_Button_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(876, 616);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.KillProcesses_Button);
            this.Controls.Add(this.Processes_DataGridView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "MainForm";
            this.Text = "Enchanced Task Manager";
            ((System.ComponentModel.ISupportInitialize)(this.Processes_DataGridView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView Processes_DataGridView;
        private System.Windows.Forms.Button FindDataByProcessName_Button;
        private System.Windows.Forms.Button KillProcesses_Button;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox ProcessName_TextBox;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox UserName_TextBox;
        private System.Windows.Forms.Button FindDataByUserName_Button;
        private System.Windows.Forms.Button ClearProcess_Button;
        private System.Windows.Forms.Button ClearUser_Button;
    }
}


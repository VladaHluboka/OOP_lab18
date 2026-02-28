namespace OOP_lab18
{
    partial class Form1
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ViewRes1 = new System.Windows.Forms.RichTextBox();
            this.buttAdd1 = new System.Windows.Forms.Button();
            this.buttSort1 = new System.Windows.Forms.Button();
            this.buttSum1 = new System.Windows.Forms.Button();
            this.buttNeg1 = new System.Windows.Forms.Button();
            this.buttArr1 = new System.Windows.Forms.Button();
            this.txtNums1 = new System.Windows.Forms.TextBox();
            this.lblNums = new System.Windows.Forms.Label();
            this.NumN1 = new System.Windows.Forms.NumericUpDown();
            this.lblN = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.buttArr2 = new System.Windows.Forms.Button();
            this.buttShowRow2 = new System.Windows.Forms.Button();
            this.buttShowCol2 = new System.Windows.Forms.Button();
            this.numSetRowM2 = new System.Windows.Forms.NumericUpDown();
            this.lblRow2 = new System.Windows.Forms.Label();
            this.lblCols2 = new System.Windows.Forms.Label();
            this.lblRows2 = new System.Windows.Forms.Label();
            this.numCols2 = new System.Windows.Forms.NumericUpDown();
            this.numRows2 = new System.Windows.Forms.NumericUpDown();
            this.txtShow2 = new System.Windows.Forms.RichTextBox();
            this.ShowMatrix2 = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumN1)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSetRowM2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCols2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRows2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ShowMatrix2)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(13, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1018, 528);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.ViewRes1);
            this.tabPage1.Controls.Add(this.buttAdd1);
            this.tabPage1.Controls.Add(this.buttSort1);
            this.tabPage1.Controls.Add(this.buttSum1);
            this.tabPage1.Controls.Add(this.buttNeg1);
            this.tabPage1.Controls.Add(this.buttArr1);
            this.tabPage1.Controls.Add(this.txtNums1);
            this.tabPage1.Controls.Add(this.lblNums);
            this.tabPage1.Controls.Add(this.NumN1);
            this.tabPage1.Controls.Add(this.lblN);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1010, 499);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Завдання 1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // ViewRes1
            // 
            this.ViewRes1.Location = new System.Drawing.Point(159, 126);
            this.ViewRes1.Name = "ViewRes1";
            this.ViewRes1.Size = new System.Drawing.Size(585, 191);
            this.ViewRes1.TabIndex = 10;
            this.ViewRes1.Text = "";
            // 
            // buttAdd1
            // 
            this.buttAdd1.Location = new System.Drawing.Point(803, 25);
            this.buttAdd1.Name = "buttAdd1";
            this.buttAdd1.Size = new System.Drawing.Size(157, 70);
            this.buttAdd1.TabIndex = 9;
            this.buttAdd1.Text = "Додати введене число до масиву";
            this.buttAdd1.UseVisualStyleBackColor = true;
            this.buttAdd1.Click += new System.EventHandler(this.buttAdd1_Click);
            // 
            // buttSort1
            // 
            this.buttSort1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttSort1.Location = new System.Drawing.Point(791, 369);
            this.buttSort1.Name = "buttSort1";
            this.buttSort1.Size = new System.Drawing.Size(154, 68);
            this.buttSort1.TabIndex = 7;
            this.buttSort1.Text = "Замінити від’ємні ел. їх квадратами і впорядкувати за зростанням\r\n";
            this.buttSort1.UseVisualStyleBackColor = true;
            this.buttSort1.Click += new System.EventHandler(this.buttSort1_Click);
            // 
            // buttSum1
            // 
            this.buttSum1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttSum1.Location = new System.Drawing.Point(526, 369);
            this.buttSum1.Name = "buttSum1";
            this.buttSum1.Size = new System.Drawing.Size(186, 68);
            this.buttSum1.TabIndex = 6;
            this.buttSum1.Text = "сума модулів, розташованих після мінімального\r\n";
            this.buttSum1.UseVisualStyleBackColor = true;
            this.buttSum1.Click += new System.EventHandler(this.buttSum1_Click);
            // 
            // buttNeg1
            // 
            this.buttNeg1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttNeg1.Location = new System.Drawing.Point(289, 369);
            this.buttNeg1.Name = "buttNeg1";
            this.buttNeg1.Size = new System.Drawing.Size(153, 68);
            this.buttNeg1.TabIndex = 5;
            this.buttNeg1.Text = "Кількість від\'ємних елементів";
            this.buttNeg1.UseVisualStyleBackColor = true;
            this.buttNeg1.Click += new System.EventHandler(this.buttNeg1_Click);
            // 
            // buttArr1
            // 
            this.buttArr1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttArr1.Location = new System.Drawing.Point(58, 369);
            this.buttArr1.Name = "buttArr1";
            this.buttArr1.Size = new System.Drawing.Size(154, 68);
            this.buttArr1.TabIndex = 4;
            this.buttArr1.Text = "Показати масив";
            this.buttArr1.UseVisualStyleBackColor = true;
            this.buttArr1.Click += new System.EventHandler(this.buttArr1_Click);
            // 
            // txtNums1
            // 
            this.txtNums1.Location = new System.Drawing.Point(526, 31);
            this.txtNums1.Name = "txtNums1";
            this.txtNums1.Size = new System.Drawing.Size(153, 22);
            this.txtNums1.TabIndex = 3;
            this.txtNums1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNums1_KeyPress);
            // 
            // lblNums
            // 
            this.lblNums.AutoSize = true;
            this.lblNums.Location = new System.Drawing.Point(325, 31);
            this.lblNums.Name = "lblNums";
            this.lblNums.Size = new System.Drawing.Size(150, 16);
            this.lblNums.TabIndex = 2;
            this.lblNums.Text = "Введіть числа масиву";
            // 
            // NumN1
            // 
            this.NumN1.Location = new System.Drawing.Point(113, 25);
            this.NumN1.Name = "NumN1";
            this.NumN1.Size = new System.Drawing.Size(120, 22);
            this.NumN1.TabIndex = 1;
            this.NumN1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumN1_KeyPress);
            // 
            // lblN
            // 
            this.lblN.AutoSize = true;
            this.lblN.Location = new System.Drawing.Point(37, 25);
            this.lblN.Name = "lblN";
            this.lblN.Size = new System.Drawing.Size(24, 16);
            this.lblN.TabIndex = 0;
            this.lblN.Text = "n =";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Transparent;
            this.tabPage2.Controls.Add(this.buttArr2);
            this.tabPage2.Controls.Add(this.buttShowRow2);
            this.tabPage2.Controls.Add(this.buttShowCol2);
            this.tabPage2.Controls.Add(this.numSetRowM2);
            this.tabPage2.Controls.Add(this.lblRow2);
            this.tabPage2.Controls.Add(this.lblCols2);
            this.tabPage2.Controls.Add(this.lblRows2);
            this.tabPage2.Controls.Add(this.numCols2);
            this.tabPage2.Controls.Add(this.numRows2);
            this.tabPage2.Controls.Add(this.txtShow2);
            this.tabPage2.Controls.Add(this.ShowMatrix2);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1010, 499);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Завдання 2";
            // 
            // buttArr2
            // 
            this.buttArr2.Location = new System.Drawing.Point(202, 408);
            this.buttArr2.Name = "buttArr2";
            this.buttArr2.Size = new System.Drawing.Size(151, 68);
            this.buttArr2.TabIndex = 10;
            this.buttArr2.Text = "Вивести масив";
            this.buttArr2.UseVisualStyleBackColor = true;
            this.buttArr2.Click += new System.EventHandler(this.buttArr2_Click);
            // 
            // buttShowRow2
            // 
            this.buttShowRow2.Location = new System.Drawing.Point(699, 408);
            this.buttShowRow2.Name = "buttShowRow2";
            this.buttShowRow2.Size = new System.Drawing.Size(151, 68);
            this.buttShowRow2.TabIndex = 9;
            this.buttShowRow2.Text = "Вивести елменти m-го рядка";
            this.buttShowRow2.UseVisualStyleBackColor = true;
            this.buttShowRow2.Click += new System.EventHandler(this.buttShowRow2_Click);
            // 
            // buttShowCol2
            // 
            this.buttShowCol2.Location = new System.Drawing.Point(457, 408);
            this.buttShowCol2.Name = "buttShowCol2";
            this.buttShowCol2.Size = new System.Drawing.Size(151, 68);
            this.buttShowCol2.TabIndex = 8;
            this.buttShowCol2.Text = "Вивести елменти другого стовпця";
            this.buttShowCol2.UseVisualStyleBackColor = true;
            this.buttShowCol2.Click += new System.EventHandler(this.buttShowCol2_Click);
            // 
            // numSetRowM2
            // 
            this.numSetRowM2.Location = new System.Drawing.Point(442, 106);
            this.numSetRowM2.Name = "numSetRowM2";
            this.numSetRowM2.Size = new System.Drawing.Size(120, 22);
            this.numSetRowM2.TabIndex = 7;
            // 
            // lblRow2
            // 
            this.lblRow2.AutoSize = true;
            this.lblRow2.Location = new System.Drawing.Point(294, 108);
            this.lblRow2.Name = "lblRow2";
            this.lblRow2.Size = new System.Drawing.Size(98, 16);
            this.lblRow2.TabIndex = 6;
            this.lblRow2.Text = "Введіть рядок";
            // 
            // lblCols2
            // 
            this.lblCols2.AutoSize = true;
            this.lblCols2.Location = new System.Drawing.Point(487, 50);
            this.lblCols2.Name = "lblCols2";
            this.lblCols2.Size = new System.Drawing.Size(142, 16);
            this.lblCols2.TabIndex = 5;
            this.lblCols2.Text = "Розмір матриці (cols)";
            // 
            // lblRows2
            // 
            this.lblRows2.AutoSize = true;
            this.lblRows2.Location = new System.Drawing.Point(33, 44);
            this.lblRows2.Name = "lblRows2";
            this.lblRows2.Size = new System.Drawing.Size(145, 16);
            this.lblRows2.TabIndex = 4;
            this.lblRows2.Text = "Розмір матриці (rows)";
            // 
            // numCols2
            // 
            this.numCols2.Location = new System.Drawing.Point(681, 50);
            this.numCols2.Name = "numCols2";
            this.numCols2.Size = new System.Drawing.Size(120, 22);
            this.numCols2.TabIndex = 3;
            this.numCols2.ValueChanged += new System.EventHandler(this.numCols2_ValueChanged);
            // 
            // numRows2
            // 
            this.numRows2.Location = new System.Drawing.Point(202, 44);
            this.numRows2.Name = "numRows2";
            this.numRows2.Size = new System.Drawing.Size(120, 22);
            this.numRows2.TabIndex = 2;
            this.numRows2.ValueChanged += new System.EventHandler(this.numRows2_ValueChanged);
            // 
            // txtShow2
            // 
            this.txtShow2.Location = new System.Drawing.Point(772, 149);
            this.txtShow2.Name = "txtShow2";
            this.txtShow2.Size = new System.Drawing.Size(163, 230);
            this.txtShow2.TabIndex = 1;
            this.txtShow2.Text = "";
            // 
            // ShowMatrix2
            // 
            this.ShowMatrix2.AllowUserToAddRows = false;
            this.ShowMatrix2.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ShowMatrix2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ShowMatrix2.Location = new System.Drawing.Point(36, 149);
            this.ShowMatrix2.Name = "ShowMatrix2";
            this.ShowMatrix2.RowHeadersWidth = 51;
            this.ShowMatrix2.RowTemplate.Height = 24;
            this.ShowMatrix2.Size = new System.Drawing.Size(681, 230);
            this.ShowMatrix2.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 550);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Лабораторна 18, варіант 6";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumN1)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSetRowM2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCols2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRows2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ShowMatrix2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button buttSum1;
        private System.Windows.Forms.Button buttNeg1;
        private System.Windows.Forms.Button buttArr1;
        private System.Windows.Forms.TextBox txtNums1;
        private System.Windows.Forms.Label lblNums;
        private System.Windows.Forms.NumericUpDown NumN1;
        private System.Windows.Forms.Label lblN;
        private System.Windows.Forms.Button buttSort1;
        private System.Windows.Forms.Button buttAdd1;
        private System.Windows.Forms.RichTextBox ViewRes1;
        private System.Windows.Forms.NumericUpDown numSetRowM2;
        private System.Windows.Forms.Label lblRow2;
        private System.Windows.Forms.Label lblCols2;
        private System.Windows.Forms.Label lblRows2;
        private System.Windows.Forms.NumericUpDown numCols2;
        private System.Windows.Forms.NumericUpDown numRows2;
        private System.Windows.Forms.RichTextBox txtShow2;
        private System.Windows.Forms.DataGridView ShowMatrix2;
        private System.Windows.Forms.Button buttArr2;
        private System.Windows.Forms.Button buttShowRow2;
        private System.Windows.Forms.Button buttShowCol2;
    }
}


namespace tyuiu.denisovld.sprint6.Task3.V14
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxTask_DLD = new TextBox();
            dataGridViewTask3_DLD = new DataGridView();
            buttonDone_DLD = new Button();
            dataGridViewResult_DLD = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask3_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_DLD).BeginInit();
            SuspendLayout();
            // 
            // textBoxTask_DLD
            // 
            textBoxTask_DLD.Location = new Point(12, 12);
            textBoxTask_DLD.Multiline = true;
            textBoxTask_DLD.Name = "textBoxTask_DLD";
            textBoxTask_DLD.ReadOnly = true;
            textBoxTask_DLD.Size = new Size(391, 342);
            textBoxTask_DLD.TabIndex = 2;
            textBoxTask_DLD.Text = "ФУНКЦИЯ с матрицей  \r\n    \r\n1   4  -5 -12  -8\r\n\r\n  -7 -20  11 -13   6\r\n\r\n   2 -12   1 -12   3\r\n\r\n  -1  -7 -20  -6  17\r\n\r\n  -3   3   2  13 -17";
            // 
            // dataGridViewTask3_DLD
            // 
            dataGridViewTask3_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask3_DLD.ColumnHeadersVisible = false;
            dataGridViewTask3_DLD.Location = new Point(420, 12);
            dataGridViewTask3_DLD.Name = "dataGridViewTask3_DLD";
            dataGridViewTask3_DLD.RowHeadersVisible = false;
            dataGridViewTask3_DLD.Size = new Size(368, 190);
            dataGridViewTask3_DLD.TabIndex = 3;
            // 
            // buttonDone_DLD
            // 
            buttonDone_DLD.BackColor = Color.FromArgb(255, 128, 255);
            buttonDone_DLD.Location = new Point(12, 360);
            buttonDone_DLD.Name = "buttonDone_DLD";
            buttonDone_DLD.Size = new Size(391, 78);
            buttonDone_DLD.TabIndex = 4;
            buttonDone_DLD.Text = "hollow knight: silksong - sea of sorrow";
            buttonDone_DLD.UseVisualStyleBackColor = false;
            buttonDone_DLD.Click += buttonDone_DLD_Click;
            // 
            // dataGridViewResult_DLD
            // 
            dataGridViewResult_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_DLD.ColumnHeadersVisible = false;
            dataGridViewResult_DLD.Location = new Point(420, 232);
            dataGridViewResult_DLD.Name = "dataGridViewResult_DLD";
            dataGridViewResult_DLD.RowHeadersVisible = false;
            dataGridViewResult_DLD.Size = new Size(368, 206);
            dataGridViewResult_DLD.TabIndex = 5;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewResult_DLD);
            Controls.Add(buttonDone_DLD);
            Controls.Add(dataGridViewTask3_DLD);
            Controls.Add(textBoxTask_DLD);
            Name = "FormMain";
            Text = "task3";
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask3_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_DLD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBoxTask_DLD;
        private DataGridView dataGridViewTask3_DLD;
        private Button buttonDone_DLD;
        private DataGridView dataGridViewResult_DLD;
    }
}

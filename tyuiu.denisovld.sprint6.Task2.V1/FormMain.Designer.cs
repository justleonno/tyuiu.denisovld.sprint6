namespace tyuiu.denisovld.sprint6.Task2.V1
{
    partial class FormMain_DLD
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
            groupBoxTask_DLD = new GroupBox();
            textBoxStop_DLD = new TextBox();
            textBoxStart_DLD = new TextBox();
            dataGridViewTask_DLD = new DataGridView();
            buttonDone_DLD = new Button();
            textBoxStartStop_DLD = new TextBox();
            checkBox1 = new CheckBox();
            Columntask2a_DLD = new DataGridViewTextBoxColumn();
            ColumnTask2_F_DLD = new DataGridViewTextBoxColumn();
            groupBoxTask_DLD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask_DLD).BeginInit();
            SuspendLayout();
            // 
            // textBoxTask_DLD
            // 
            textBoxTask_DLD.Location = new Point(6, 22);
            textBoxTask_DLD.Multiline = true;
            textBoxTask_DLD.Name = "textBoxTask_DLD";
            textBoxTask_DLD.ReadOnly = true;
            textBoxTask_DLD.Size = new Size(421, 255);
            textBoxTask_DLD.TabIndex = 0;
            textBoxTask_DLD.Text = "Напишите границы табулирования функции f(x) ";
            // 
            // groupBoxTask_DLD
            // 
            groupBoxTask_DLD.Controls.Add(textBoxTask_DLD);
            groupBoxTask_DLD.Location = new Point(12, 12);
            groupBoxTask_DLD.Name = "groupBoxTask_DLD";
            groupBoxTask_DLD.Size = new Size(442, 293);
            groupBoxTask_DLD.TabIndex = 1;
            groupBoxTask_DLD.TabStop = false;
            groupBoxTask_DLD.Text = "Task";
            // 
            // textBoxStop_DLD
            // 
            textBoxStop_DLD.Location = new Point(147, 355);
            textBoxStop_DLD.Name = "textBoxStop_DLD";
            textBoxStop_DLD.Size = new Size(135, 23);
            textBoxStop_DLD.TabIndex = 2;
            // 
            // textBoxStart_DLD
            // 
            textBoxStart_DLD.Location = new Point(12, 355);
            textBoxStart_DLD.Name = "textBoxStart_DLD";
            textBoxStart_DLD.Size = new Size(129, 23);
            textBoxStart_DLD.TabIndex = 3;
            // 
            // dataGridViewTask_DLD
            // 
            dataGridViewTask_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask_DLD.Columns.AddRange(new DataGridViewColumn[] { Columntask2a_DLD, ColumnTask2_F_DLD });
            dataGridViewTask_DLD.Location = new Point(460, 12);
            dataGridViewTask_DLD.Name = "dataGridViewTask_DLD";
            dataGridViewTask_DLD.RowHeadersVisible = false;
            dataGridViewTask_DLD.Size = new Size(318, 426);
            dataGridViewTask_DLD.TabIndex = 4;
            // 
            // buttonDone_DLD
            // 
            buttonDone_DLD.BackColor = Color.MediumSpringGreen;
            buttonDone_DLD.Location = new Point(298, 328);
            buttonDone_DLD.Name = "buttonDone_DLD";
            buttonDone_DLD.Size = new Size(141, 95);
            buttonDone_DLD.TabIndex = 5;
            buttonDone_DLD.Text = "#lmao";
            buttonDone_DLD.UseVisualStyleBackColor = false;
            buttonDone_DLD.Click += buttonDone_DLD_Click;
            // 
            // textBoxStartStop_DLD
            // 
            textBoxStartStop_DLD.Location = new Point(12, 326);
            textBoxStartStop_DLD.Name = "textBoxStartStop_DLD";
            textBoxStartStop_DLD.ReadOnly = true;
            textBoxStartStop_DLD.Size = new Size(270, 23);
            textBoxStartStop_DLD.TabIndex = 6;
            textBoxStartStop_DLD.Text = "Начало функции:            Конец функции:";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(760, 5);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(82, 19);
            checkBox1.TabIndex = 7;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // Columntask2a_DLD
            // 
            Columntask2a_DLD.HeaderText = "X";
            Columntask2a_DLD.Name = "Columntask2a_DLD";
            Columntask2a_DLD.ReadOnly = true;
            // 
            // ColumnTask2_F_DLD
            // 
            ColumnTask2_F_DLD.HeaderText = "F(X)";
            ColumnTask2_F_DLD.Name = "ColumnTask2_F_DLD";
            // 
            // FormMain_DLD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 450);
            Controls.Add(checkBox1);
            Controls.Add(textBoxStartStop_DLD);
            Controls.Add(buttonDone_DLD);
            Controls.Add(dataGridViewTask_DLD);
            Controls.Add(textBoxStart_DLD);
            Controls.Add(textBoxStop_DLD);
            Controls.Add(groupBoxTask_DLD);
            Name = "FormMain_DLD";
            Text = "sprint6 task2 denisos";
            Load += FormMain_Load;
            groupBoxTask_DLD.ResumeLayout(false);
            groupBoxTask_DLD.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask_DLD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxTask_DLD;
        private GroupBox groupBoxTask_DLD;
        private TextBox textBoxStop_DLD;
        private TextBox textBoxStart_DLD;
        private DataGridView dataGridViewTask_DLD;
        private Button buttonDone_DLD;
        private TextBox textBoxStartStop_DLD;
        private CheckBox checkBox1;
        private DataGridViewTextBoxColumn Columntask2a_DLD;
        private DataGridViewTextBoxColumn ColumnTask2_F_DLD;
    }
}

namespace tyuiu.denisovld.sprint6.Task7.V11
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
            dataGridViewInitial_DLD = new DataGridView();
            dataGridViewDone_DLD = new DataGridView();
            buttonOpen_DLD = new Button();
            buttonDone_DLD = new Button();
            buttonSave_DLD = new Button();
            openFileDialogTask7_DLD = new OpenFileDialog();
            saveFileDialogTask7_DLD = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInitial_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDone_DLD).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewInitial_DLD
            // 
            dataGridViewInitial_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInitial_DLD.Location = new Point(12, 189);
            dataGridViewInitial_DLD.Name = "dataGridViewInitial_DLD";
            dataGridViewInitial_DLD.Size = new Size(372, 381);
            dataGridViewInitial_DLD.TabIndex = 0;
            // 
            // dataGridViewDone_DLD
            // 
            dataGridViewDone_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDone_DLD.Location = new Point(482, 189);
            dataGridViewDone_DLD.Name = "dataGridViewDone_DLD";
            dataGridViewDone_DLD.Size = new Size(383, 381);
            dataGridViewDone_DLD.TabIndex = 1;
            // 
            // buttonOpen_DLD
            // 
            buttonOpen_DLD.Location = new Point(12, 19);
            buttonOpen_DLD.Name = "buttonOpen_DLD";
            buttonOpen_DLD.Size = new Size(106, 99);
            buttonOpen_DLD.TabIndex = 2;
            buttonOpen_DLD.Text = "Open";
            buttonOpen_DLD.UseVisualStyleBackColor = true;
            buttonOpen_DLD.Click += buttonOpen_Click;
            // 
            // buttonDone_DLD
            // 
            buttonDone_DLD.Location = new Point(124, 21);
            buttonDone_DLD.Name = "buttonDone_DLD";
            buttonDone_DLD.Size = new Size(101, 97);
            buttonDone_DLD.TabIndex = 3;
            buttonDone_DLD.Text = "Use";
            buttonDone_DLD.UseVisualStyleBackColor = true;
            buttonDone_DLD.Click += buttonDone_DLD_Click;
            // 
            // buttonSave_DLD
            // 
            buttonSave_DLD.Location = new Point(231, 21);
            buttonSave_DLD.Name = "buttonSave_DLD";
            buttonSave_DLD.Size = new Size(106, 97);
            buttonSave_DLD.TabIndex = 4;
            buttonSave_DLD.Text = "Save";
            buttonSave_DLD.UseVisualStyleBackColor = true;
            buttonSave_DLD.Click += buttonSave_DLD_Click;
            // 
            // openFileDialogTask7_DLD
            // 
            openFileDialogTask7_DLD.FileName = "openFileDialogTask7_DLD";
            // 
            // saveFileDialogTask7_DLD
            // 
            saveFileDialogTask7_DLD.AutoUpgradeEnabled = false;
            saveFileDialogTask7_DLD.FileName = "saveFileDialogTask7_DLD";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(877, 582);
            Controls.Add(buttonSave_DLD);
            Controls.Add(buttonDone_DLD);
            Controls.Add(buttonOpen_DLD);
            Controls.Add(dataGridViewDone_DLD);
            Controls.Add(dataGridViewInitial_DLD);
            Name = "FormMain";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewInitial_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDone_DLD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewInitial_DLD;
        private DataGridView dataGridViewDone_DLD;
        private Button buttonOpen_DLD;
        private Button buttonDone_DLD;
        private Button buttonSave_DLD;
        private OpenFileDialog openFileDialogTask7_DLD;
        private SaveFileDialog saveFileDialogTask7_DLD;
    }
}

namespace tyuiu.denisovld.sprint6.Task6.V4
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
            components = new System.ComponentModel.Container();
            buttonDone_DLD = new Button();
            buttonSave_DLD = new Button();
            buttonAbout_DLD = new Button();
            textBoxDone_DLD = new TextBox();
            textBoxInitial_DLD = new TextBox();
            panelUpper_DLD = new Panel();
            groupBoxDown_DLD = new GroupBox();
            splitContainerTexts_DLD = new SplitContainer();
            openFileDialogTask6_DLD = new OpenFileDialog();
            toolTipTask6_DLD = new ToolTip(components);
            groupBoxDown_DLD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerTexts_DLD).BeginInit();
            splitContainerTexts_DLD.Panel1.SuspendLayout();
            splitContainerTexts_DLD.Panel2.SuspendLayout();
            splitContainerTexts_DLD.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone_DLD
            // 
            buttonDone_DLD.Location = new Point(12, 12);
            buttonDone_DLD.Name = "buttonDone_DLD";
            buttonDone_DLD.Size = new Size(124, 100);
            buttonDone_DLD.TabIndex = 0;
            buttonDone_DLD.Text = "Открыть файл";
            toolTipTask6_DLD.SetToolTip(buttonDone_DLD, "Открыть файл\r\nВыберите нужный файл!\r\n");
            buttonDone_DLD.UseVisualStyleBackColor = true;
            buttonDone_DLD.Click += buttonDone_DLD_Click;
            // 
            // buttonSave_DLD
            // 
            buttonSave_DLD.Enabled = false;
            buttonSave_DLD.Location = new Point(142, 11);
            buttonSave_DLD.Name = "buttonSave_DLD";
            buttonSave_DLD.Size = new Size(129, 101);
            buttonSave_DLD.TabIndex = 1;
            buttonSave_DLD.Text = "Функция";
            toolTipTask6_DLD.SetToolTip(buttonSave_DLD, "Используйте функцию");
            buttonSave_DLD.UseVisualStyleBackColor = true;
            buttonSave_DLD.Click += buttonSave_DLD_Click;
            // 
            // buttonAbout_DLD
            // 
            buttonAbout_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAbout_DLD.Location = new Point(861, 12);
            buttonAbout_DLD.Name = "buttonAbout_DLD";
            buttonAbout_DLD.Size = new Size(111, 100);
            buttonAbout_DLD.TabIndex = 2;
            buttonAbout_DLD.Text = "Сведения";
            toolTipTask6_DLD.SetToolTip(buttonAbout_DLD, "Сведения о создателе формы");
            buttonAbout_DLD.UseVisualStyleBackColor = true;
            buttonAbout_DLD.Click += buttonAbout_DLD_Click;
            // 
            // textBoxDone_DLD
            // 
            textBoxDone_DLD.Dock = DockStyle.Fill;
            textBoxDone_DLD.Location = new Point(0, 0);
            textBoxDone_DLD.Multiline = true;
            textBoxDone_DLD.Name = "textBoxDone_DLD";
            textBoxDone_DLD.Size = new Size(507, 450);
            textBoxDone_DLD.TabIndex = 3;
            // 
            // textBoxInitial_DLD
            // 
            textBoxInitial_DLD.Dock = DockStyle.Fill;
            textBoxInitial_DLD.Location = new Point(0, 0);
            textBoxInitial_DLD.Multiline = true;
            textBoxInitial_DLD.Name = "textBoxInitial_DLD";
            textBoxInitial_DLD.Size = new Size(467, 450);
            textBoxInitial_DLD.TabIndex = 4;
            // 
            // panelUpper_DLD
            // 
            panelUpper_DLD.BackColor = SystemColors.ActiveCaption;
            panelUpper_DLD.Dock = DockStyle.Top;
            panelUpper_DLD.Location = new Point(0, 0);
            panelUpper_DLD.Name = "panelUpper_DLD";
            panelUpper_DLD.Size = new Size(984, 133);
            panelUpper_DLD.TabIndex = 5;
            // 
            // groupBoxDown_DLD
            // 
            groupBoxDown_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxDown_DLD.Controls.Add(splitContainerTexts_DLD);
            groupBoxDown_DLD.Location = new Point(0, 189);
            groupBoxDown_DLD.Name = "groupBoxDown_DLD";
            groupBoxDown_DLD.Size = new Size(984, 472);
            groupBoxDown_DLD.TabIndex = 0;
            groupBoxDown_DLD.TabStop = false;
            groupBoxDown_DLD.Text = "Ввод и Вывод";
            // 
            // splitContainerTexts_DLD
            // 
            splitContainerTexts_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainerTexts_DLD.Location = new Point(3, 19);
            splitContainerTexts_DLD.Name = "splitContainerTexts_DLD";
            // 
            // splitContainerTexts_DLD.Panel1
            // 
            splitContainerTexts_DLD.Panel1.Controls.Add(textBoxInitial_DLD);
            // 
            // splitContainerTexts_DLD.Panel2
            // 
            splitContainerTexts_DLD.Panel2.Controls.Add(textBoxDone_DLD);
            splitContainerTexts_DLD.Size = new Size(978, 450);
            splitContainerTexts_DLD.SplitterDistance = 467;
            splitContainerTexts_DLD.TabIndex = 0;
            // 
            // openFileDialogTask6_DLD
            // 
            openFileDialogTask6_DLD.FileName = "openFileDialogTask6_DLD";
            // 
            // toolTipTask6_DLD
            // 
            toolTipTask6_DLD.ToolTipIcon = ToolTipIcon.Info;
            toolTipTask6_DLD.ToolTipTitle = "Сведения";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 661);
            Controls.Add(buttonAbout_DLD);
            Controls.Add(buttonSave_DLD);
            Controls.Add(buttonDone_DLD);
            Controls.Add(panelUpper_DLD);
            Controls.Add(groupBoxDown_DLD);
            MinimumSize = new Size(1000, 700);
            Name = "FormMain";
            Text = "task6v4";
            groupBoxDown_DLD.ResumeLayout(false);
            splitContainerTexts_DLD.Panel1.ResumeLayout(false);
            splitContainerTexts_DLD.Panel1.PerformLayout();
            splitContainerTexts_DLD.Panel2.ResumeLayout(false);
            splitContainerTexts_DLD.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerTexts_DLD).EndInit();
            splitContainerTexts_DLD.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button buttonDone_DLD;
        private Button buttonSave_DLD;
        private Button buttonAbout_DLD;
        private TextBox textBoxDone_DLD;
        private TextBox textBoxInitial_DLD;
        private Panel panelUpper_DLD;
        private GroupBox groupBoxDown_DLD;
        private SplitContainer splitContainerTexts_DLD;
        private OpenFileDialog openFileDialogTask6_DLD;
        private ToolTip toolTipTask6_DLD;
    }
}

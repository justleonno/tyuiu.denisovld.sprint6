namespace tyuiu.denisovld.sprint6.Task0.V11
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonDone = new Button();
            textBoxTask_DLD = new TextBox();
            pictureBoxTask0 = new PictureBox();
            pictureBoxtask0b_DLD = new PictureBox();
            textBoxVarX_DLD = new TextBox();
            textBoxVvodDannihTask0_DLD = new TextBox();
            groupBoxVvod_DLD = new GroupBox();
            groupBoxTask_DLD = new GroupBox();
            buttonTask0_DLD = new Button();
            textBoxResult_DLD = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTask0).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxtask0b_DLD).BeginInit();
            groupBoxVvod_DLD.SuspendLayout();
            groupBoxTask_DLD.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(582, 410);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(162, 50);
            buttonDone.TabIndex = 0;
            buttonDone.Text = "buttonDone";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // textBoxTask_DLD
            // 
            textBoxTask_DLD.BackColor = SystemColors.Control;
            textBoxTask_DLD.Location = new Point(6, 22);
            textBoxTask_DLD.Multiline = true;
            textBoxTask_DLD.Name = "textBoxTask_DLD";
            textBoxTask_DLD.ReadOnly = true;
            textBoxTask_DLD.Size = new Size(422, 260);
            textBoxTask_DLD.TabIndex = 1;
            textBoxTask_DLD.Text = "Введите переменную Х";
            // 
            // pictureBoxTask0
            // 
            pictureBoxTask0.Image = (Image)resources.GetObject("pictureBoxTask0.Image");
            pictureBoxTask0.Location = new Point(274, 29);
            pictureBoxTask0.Name = "pictureBoxTask0";
            pictureBoxTask0.Size = new Size(0, 0);
            pictureBoxTask0.TabIndex = 2;
            pictureBoxTask0.TabStop = false;
            // 
            // pictureBoxtask0b_DLD
            // 
            pictureBoxtask0b_DLD.Image = (Image)resources.GetObject("pictureBoxtask0b_DLD.Image");
            pictureBoxtask0b_DLD.Location = new Point(483, 29);
            pictureBoxtask0b_DLD.Name = "pictureBoxtask0b_DLD";
            pictureBoxtask0b_DLD.Size = new Size(287, 56);
            pictureBoxtask0b_DLD.TabIndex = 3;
            pictureBoxtask0b_DLD.TabStop = false;
            // 
            // textBoxVarX_DLD
            // 
            textBoxVarX_DLD.Location = new Point(6, 65);
            textBoxVarX_DLD.Name = "textBoxVarX_DLD";
            textBoxVarX_DLD.Size = new Size(430, 23);
            textBoxVarX_DLD.TabIndex = 4;
            // 
            // textBoxVvodDannihTask0_DLD
            // 
            textBoxVvodDannihTask0_DLD.BackColor = SystemColors.ControlLight;
            textBoxVvodDannihTask0_DLD.Location = new Point(6, 36);
            textBoxVvodDannihTask0_DLD.Name = "textBoxVvodDannihTask0_DLD";
            textBoxVvodDannihTask0_DLD.ReadOnly = true;
            textBoxVvodDannihTask0_DLD.Size = new Size(194, 23);
            textBoxVvodDannihTask0_DLD.TabIndex = 5;
            textBoxVvodDannihTask0_DLD.Text = "Переменная Х";
            // 
            // groupBoxVvod_DLD
            // 
            groupBoxVvod_DLD.BackColor = SystemColors.Control;
            groupBoxVvod_DLD.Controls.Add(textBoxVarX_DLD);
            groupBoxVvod_DLD.Controls.Add(textBoxVvodDannihTask0_DLD);
            groupBoxVvod_DLD.Location = new Point(23, 332);
            groupBoxVvod_DLD.Name = "groupBoxVvod_DLD";
            groupBoxVvod_DLD.Size = new Size(442, 115);
            groupBoxVvod_DLD.TabIndex = 6;
            groupBoxVvod_DLD.TabStop = false;
            groupBoxVvod_DLD.Text = "Ввод Данных";
            // 
            // groupBoxTask_DLD
            // 
            groupBoxTask_DLD.BackColor = SystemColors.Control;
            groupBoxTask_DLD.Controls.Add(textBoxTask_DLD);
            groupBoxTask_DLD.Location = new Point(23, 29);
            groupBoxTask_DLD.Name = "groupBoxTask_DLD";
            groupBoxTask_DLD.Size = new Size(436, 288);
            groupBoxTask_DLD.TabIndex = 7;
            groupBoxTask_DLD.TabStop = false;
            groupBoxTask_DLD.Text = "Условие";
            // 
            // buttonTask0_DLD
            // 
            buttonTask0_DLD.ForeColor = SystemColors.ActiveCaptionText;
            buttonTask0_DLD.Location = new Point(534, 332);
            buttonTask0_DLD.Name = "buttonTask0_DLD";
            buttonTask0_DLD.Size = new Size(207, 66);
            buttonTask0_DLD.TabIndex = 8;
            buttonTask0_DLD.Text = "Выполнить";
            buttonTask0_DLD.UseVisualStyleBackColor = true;
            buttonTask0_DLD.Click += buttonTask0_DLD_Click;
            // 
            // textBoxResult_DLD
            // 
            textBoxResult_DLD.AcceptsReturn = true;
            textBoxResult_DLD.Location = new Point(534, 424);
            textBoxResult_DLD.Name = "textBoxResult_DLD";
            textBoxResult_DLD.ReadOnly = true;
            textBoxResult_DLD.Size = new Size(207, 23);
            textBoxResult_DLD.TabIndex = 9;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(799, 486);
            Controls.Add(textBoxResult_DLD);
            Controls.Add(buttonTask0_DLD);
            Controls.Add(groupBoxTask_DLD);
            Controls.Add(groupBoxVvod_DLD);
            Controls.Add(pictureBoxtask0b_DLD);
            Controls.Add(pictureBoxTask0);
            ForeColor = SystemColors.Control;
            Name = "FormMain";
            Text = "Спринт 6 | Таск 0 | Вариант 11 | Денисов Л. Д";
            ((System.ComponentModel.ISupportInitialize)pictureBoxTask0).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxtask0b_DLD).EndInit();
            groupBoxVvod_DLD.ResumeLayout(false);
            groupBoxVvod_DLD.PerformLayout();
            groupBoxTask_DLD.ResumeLayout(false);
            groupBoxTask_DLD.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonTask0_DLD;
        private Button buttonDone;
        private TextBox textBoxTask_DLD;
        private PictureBox pictureBoxTask0;
        private PictureBox pictureBoxtask0b_DLD;
        private TextBox textBoxVarX_DLD;
        private TextBox textBoxVvodDannihTask0_DLD;
        private GroupBox groupBoxVvod_DLD;
        private GroupBox groupBoxTask_DLD;
        private TextBox textBoxResult_DLD;
    }
}

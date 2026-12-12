namespace tyuiu.denisovld.sprint6.Task1.V20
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
            groupBoxTask1_DLD = new GroupBox();
            textBoxTask1_DLD = new TextBox();
            groupBoxResultTask1_DLD = new GroupBox();
            textBoxResultTask1_DLD = new TextBox();
            textBoxStopTask1_DLD = new TextBox();
            textBoxStartTask1_DLD = new TextBox();
            buttonResulttask1_DLD = new Button();
            groupBoxTask1_DLD.SuspendLayout();
            groupBoxResultTask1_DLD.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask1_DLD
            // 
            groupBoxTask1_DLD.Controls.Add(textBoxTask1_DLD);
            groupBoxTask1_DLD.FlatStyle = FlatStyle.Flat;
            groupBoxTask1_DLD.Location = new Point(21, 12);
            groupBoxTask1_DLD.Name = "groupBoxTask1_DLD";
            groupBoxTask1_DLD.Size = new Size(425, 285);
            groupBoxTask1_DLD.TabIndex = 0;
            groupBoxTask1_DLD.TabStop = false;
            groupBoxTask1_DLD.Text = "Условие";
            // 
            // textBoxTask1_DLD
            // 
            textBoxTask1_DLD.Location = new Point(6, 22);
            textBoxTask1_DLD.Multiline = true;
            textBoxTask1_DLD.Name = "textBoxTask1_DLD";
            textBoxTask1_DLD.ReadOnly = true;
            textBoxTask1_DLD.Size = new Size(402, 245);
            textBoxTask1_DLD.TabIndex = 1;
            textBoxTask1_DLD.Text = "Табулирование функции от -5 до 5";
            // 
            // groupBoxResultTask1_DLD
            // 
            groupBoxResultTask1_DLD.Controls.Add(textBoxResultTask1_DLD);
            groupBoxResultTask1_DLD.Location = new Point(467, 12);
            groupBoxResultTask1_DLD.Name = "groupBoxResultTask1_DLD";
            groupBoxResultTask1_DLD.Size = new Size(303, 414);
            groupBoxResultTask1_DLD.TabIndex = 1;
            groupBoxResultTask1_DLD.TabStop = false;
            groupBoxResultTask1_DLD.Text = "Result";
            // 
            // textBoxResultTask1_DLD
            // 
            textBoxResultTask1_DLD.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxResultTask1_DLD.Location = new Point(15, 22);
            textBoxResultTask1_DLD.Multiline = true;
            textBoxResultTask1_DLD.Name = "textBoxResultTask1_DLD";
            textBoxResultTask1_DLD.ReadOnly = true;
            textBoxResultTask1_DLD.ScrollBars = ScrollBars.Vertical;
            textBoxResultTask1_DLD.Size = new Size(270, 374);
            textBoxResultTask1_DLD.TabIndex = 0;
            // 
            // textBoxStopTask1_DLD
            // 
            textBoxStopTask1_DLD.Location = new Point(168, 368);
            textBoxStopTask1_DLD.Name = "textBoxStopTask1_DLD";
            textBoxStopTask1_DLD.Size = new Size(148, 23);
            textBoxStopTask1_DLD.TabIndex = 2;
            // 
            // textBoxStartTask1_DLD
            // 
            textBoxStartTask1_DLD.Location = new Point(27, 368);
            textBoxStartTask1_DLD.Name = "textBoxStartTask1_DLD";
            textBoxStartTask1_DLD.Size = new Size(135, 23);
            textBoxStartTask1_DLD.TabIndex = 3;
            // 
            // buttonResulttask1_DLD
            // 
            buttonResulttask1_DLD.BackColor = Color.SpringGreen;
            buttonResulttask1_DLD.Location = new Point(322, 322);
            buttonResulttask1_DLD.Name = "buttonResulttask1_DLD";
            buttonResulttask1_DLD.Size = new Size(124, 95);
            buttonResulttask1_DLD.TabIndex = 4;
            buttonResulttask1_DLD.Text = "Resultation";
            buttonResulttask1_DLD.UseVisualStyleBackColor = false;
            buttonResulttask1_DLD.Click += buttonResulttask1_DLD_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonResulttask1_DLD);
            Controls.Add(textBoxStartTask1_DLD);
            Controls.Add(textBoxStopTask1_DLD);
            Controls.Add(groupBoxResultTask1_DLD);
            Controls.Add(groupBoxTask1_DLD);
            Name = "FormMain";
            Text = "SPRINT 6 DENISOVLD TASK1 V20";
            groupBoxTask1_DLD.ResumeLayout(false);
            groupBoxTask1_DLD.PerformLayout();
            groupBoxResultTask1_DLD.ResumeLayout(false);
            groupBoxResultTask1_DLD.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxTask1_DLD;
        private GroupBox groupBoxResultTask1_DLD;
        private TextBox textBoxResultTask1_DLD;
        private TextBox textBoxTask1_DLD;
        private TextBox textBoxStopTask1_DLD;
        private TextBox textBoxStartTask1_DLD;
        private Button buttonResulttask1_DLD;
    }
}

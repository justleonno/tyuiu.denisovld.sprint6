namespace tyuiu.denisovld.sprint6.Task4.V2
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            chartTask4_DLD = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDone_DLD = new Button();
            textBoxTask_DLD = new TextBox();
            textBoxResult_DLD = new TextBox();
            textBoxStart_DLD = new TextBox();
            textBoxStop_DLD = new TextBox();
            buttonDunno_DLD = new Button();
            panelUpper_DLD = new Panel();
            ((System.ComponentModel.ISupportInitialize)chartTask4_DLD).BeginInit();
            SuspendLayout();
            // 
            // chartTask4_DLD
            // 
            chartArea1.Name = "ChartArea1";
            chartTask4_DLD.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartTask4_DLD.Legends.Add(legend1);
            chartTask4_DLD.Location = new Point(332, 122);
            chartTask4_DLD.Name = "chartTask4_DLD";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series2";
            chartTask4_DLD.Series.Add(series1);
            chartTask4_DLD.Size = new Size(756, 511);
            chartTask4_DLD.TabIndex = 0;
            chartTask4_DLD.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "График функции";
            chartTask4_DLD.Titles.Add(title1);
            // 
            // buttonDone_DLD
            // 
            buttonDone_DLD.BackColor = Color.LawnGreen;
            buttonDone_DLD.Location = new Point(690, 12);
            buttonDone_DLD.Name = "buttonDone_DLD";
            buttonDone_DLD.Size = new Size(192, 104);
            buttonDone_DLD.TabIndex = 1;
            buttonDone_DLD.Text = "Done";
            buttonDone_DLD.UseVisualStyleBackColor = false;
            buttonDone_DLD.Click += buttonDone_DLD_Click;
            // 
            // textBoxTask_DLD
            // 
            textBoxTask_DLD.BorderStyle = BorderStyle.None;
            textBoxTask_DLD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxTask_DLD.Location = new Point(332, 12);
            textBoxTask_DLD.Name = "textBoxTask_DLD";
            textBoxTask_DLD.ReadOnly = true;
            textBoxTask_DLD.Size = new Size(343, 22);
            textBoxTask_DLD.TabIndex = 2;
            textBoxTask_DLD.Text = "Введите границы функции f(x)";
            // 
            // textBoxResult_DLD
            // 
            textBoxResult_DLD.Location = new Point(12, 12);
            textBoxResult_DLD.Multiline = true;
            textBoxResult_DLD.Name = "textBoxResult_DLD";
            textBoxResult_DLD.Size = new Size(304, 621);
            textBoxResult_DLD.TabIndex = 3;
            // 
            // textBoxStart_DLD
            // 
            textBoxStart_DLD.Location = new Point(332, 93);
            textBoxStart_DLD.Name = "textBoxStart_DLD";
            textBoxStart_DLD.Size = new Size(161, 23);
            textBoxStart_DLD.TabIndex = 4;
            // 
            // textBoxStop_DLD
            // 
            textBoxStop_DLD.Location = new Point(520, 93);
            textBoxStop_DLD.Name = "textBoxStop_DLD";
            textBoxStop_DLD.Size = new Size(155, 23);
            textBoxStop_DLD.TabIndex = 5;
            // 
            // buttonDunno_DLD
            // 
            buttonDunno_DLD.FlatStyle = FlatStyle.System;
            buttonDunno_DLD.Location = new Point(888, 12);
            buttonDunno_DLD.Name = "buttonDunno_DLD";
            buttonDunno_DLD.Size = new Size(200, 104);
            buttonDunno_DLD.TabIndex = 6;
            buttonDunno_DLD.Text = "Save";
            buttonDunno_DLD.UseVisualStyleBackColor = true;
            buttonDunno_DLD.Click += buttonDunno_DLD_Click;
            // 
            // panelUpper_DLD
            // 
            panelUpper_DLD.BackColor = SystemColors.ActiveCaption;
            panelUpper_DLD.Dock = DockStyle.Top;
            panelUpper_DLD.Location = new Point(0, 0);
            panelUpper_DLD.Name = "panelUpper_DLD";
            panelUpper_DLD.Size = new Size(1100, 123);
            panelUpper_DLD.TabIndex = 7;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1100, 645);
            Controls.Add(buttonDunno_DLD);
            Controls.Add(textBoxStop_DLD);
            Controls.Add(textBoxStart_DLD);
            Controls.Add(textBoxResult_DLD);
            Controls.Add(textBoxTask_DLD);
            Controls.Add(buttonDone_DLD);
            Controls.Add(chartTask4_DLD);
            Controls.Add(panelUpper_DLD);
            MinimumSize = new Size(500, 500);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterParent;
            Text = "TASK4";
            ((System.ComponentModel.ISupportInitialize)chartTask4_DLD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartTask4_DLD;
        private Button buttonDone_DLD;
        private TextBox textBoxTask_DLD;
        private TextBox textBoxResult_DLD;
        private TextBox textBoxStart_DLD;
        private TextBox textBoxStop_DLD;
        private Button buttonDunno_DLD;
        private Panel panelUpper_DLD;
    }
}

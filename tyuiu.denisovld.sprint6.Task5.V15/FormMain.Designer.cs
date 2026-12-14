namespace tyuiu.denisovld.sprint6.Task5.V15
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
            dataGridViewFunction_DLD = new DataGridView();
            chartResult_DLD = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDone_DLD = new Button();
            buttonSave_DLD = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartResult_DLD).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewFunction_DLD
            // 
            dataGridViewFunction_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_DLD.ColumnHeadersVisible = false;
            dataGridViewFunction_DLD.Location = new Point(12, 12);
            dataGridViewFunction_DLD.Name = "dataGridViewFunction_DLD";
            dataGridViewFunction_DLD.RowHeadersVisible = false;
            dataGridViewFunction_DLD.Size = new Size(316, 611);
            dataGridViewFunction_DLD.TabIndex = 0;
            // 
            // chartResult_DLD
            // 
            chartArea1.Name = "ChartArea1";
            chartResult_DLD.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartResult_DLD.Legends.Add(legend1);
            chartResult_DLD.Location = new Point(334, 143);
            chartResult_DLD.Name = "chartResult_DLD";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartResult_DLD.Series.Add(series1);
            chartResult_DLD.Size = new Size(646, 480);
            chartResult_DLD.TabIndex = 1;
            chartResult_DLD.Text = "chart1";
            // 
            // buttonDone_DLD
            // 
            buttonDone_DLD.BackColor = Color.Lime;
            buttonDone_DLD.Location = new Point(674, 12);
            buttonDone_DLD.Name = "buttonDone_DLD";
            buttonDone_DLD.Size = new Size(154, 125);
            buttonDone_DLD.TabIndex = 2;
            buttonDone_DLD.Text = "DONE";
            buttonDone_DLD.UseVisualStyleBackColor = false;
            buttonDone_DLD.Click += buttonDone_DLD_Click;
            // 
            // buttonSave_DLD
            // 
            buttonSave_DLD.BackColor = Color.Lavender;
            buttonSave_DLD.Location = new Point(834, 12);
            buttonSave_DLD.Name = "buttonSave_DLD";
            buttonSave_DLD.Size = new Size(146, 125);
            buttonSave_DLD.TabIndex = 3;
            buttonSave_DLD.Text = "SAVE AND SOUND";
            buttonSave_DLD.UseVisualStyleBackColor = false;
            buttonSave_DLD.Click += buttonSave_DLD_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(992, 635);
            Controls.Add(buttonSave_DLD);
            Controls.Add(buttonDone_DLD);
            Controls.Add(chartResult_DLD);
            Controls.Add(dataGridViewFunction_DLD);
            Name = "FormMain";
            Text = "task5";
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartResult_DLD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewFunction_DLD;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_DLD;
        private Button buttonDone_DLD;
        private Button buttonSave_DLD;
    }
}

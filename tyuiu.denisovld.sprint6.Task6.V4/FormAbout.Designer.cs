namespace tyuiu.denisovld.sprint6.Task6.V4
{
    partial class FormAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            textBoxAbout_DLD = new TextBox();
            pictureBoxAbout_DLD = new PictureBox();
            buttonOK_DLD = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAbout_DLD).BeginInit();
            SuspendLayout();
            // 
            // textBoxAbout_DLD
            // 
            textBoxAbout_DLD.Location = new Point(197, 106);
            textBoxAbout_DLD.Multiline = true;
            textBoxAbout_DLD.Name = "textBoxAbout_DLD";
            textBoxAbout_DLD.ReadOnly = true;
            textBoxAbout_DLD.Size = new Size(346, 166);
            textBoxAbout_DLD.TabIndex = 1;
            textBoxAbout_DLD.Text = "леончик сделал этот таск6 вариант 4 спринт6 асоиуб-26";
            // 
            // pictureBoxAbout_DLD
            // 
            pictureBoxAbout_DLD.Image = (Image)resources.GetObject("pictureBoxAbout_DLD.Image");
            pictureBoxAbout_DLD.Location = new Point(-77, 26);
            pictureBoxAbout_DLD.Name = "pictureBoxAbout_DLD";
            pictureBoxAbout_DLD.Size = new Size(366, 382);
            pictureBoxAbout_DLD.TabIndex = 1;
            pictureBoxAbout_DLD.TabStop = false;
            // 
            // buttonOK_DLD
            // 
            buttonOK_DLD.BackColor = Color.DodgerBlue;
            buttonOK_DLD.Location = new Point(378, 274);
            buttonOK_DLD.Name = "buttonOK_DLD";
            buttonOK_DLD.Size = new Size(85, 29);
            buttonOK_DLD.TabIndex = 0;
            buttonOK_DLD.Text = "#ok";
            buttonOK_DLD.UseVisualStyleBackColor = false;
            buttonOK_DLD.Click += buttonOK_DLD_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 315);
            Controls.Add(buttonOK_DLD);
            Controls.Add(textBoxAbout_DLD);
            Controls.Add(pictureBoxAbout_DLD);
            Name = "FormAbout";
            Text = "Information";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAbout_DLD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxAbout_DLD;
        private PictureBox pictureBoxAbout_DLD;
        private Button buttonOK_DLD;
    }
}
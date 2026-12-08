namespace Tyuiu.GilevaAP.Sprint6.Task7.V27
{
    partial class FormAbout_GAP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout_GAP));
            textBox1 = new TextBox();
            pictureBoxMe_GAP = new PictureBox();
            buttonOK_GAP = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMe_GAP).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Menu;
            textBox1.Location = new Point(305, 16);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(670, 312);
            textBox1.TabIndex = 2;
            textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // pictureBoxMe_GAP
            // 
            pictureBoxMe_GAP.Image = Properties.Resources.IMG_2216;
            pictureBoxMe_GAP.Location = new Point(27, 16);
            pictureBoxMe_GAP.Name = "pictureBoxMe_GAP";
            pictureBoxMe_GAP.Size = new Size(252, 316);
            pictureBoxMe_GAP.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxMe_GAP.TabIndex = 3;
            pictureBoxMe_GAP.TabStop = false;
            // 
            // buttonOK_GAP
            // 
            buttonOK_GAP.Location = new Point(896, 278);
            buttonOK_GAP.Name = "buttonOK_GAP";
            buttonOK_GAP.Size = new Size(74, 46);
            buttonOK_GAP.TabIndex = 4;
            buttonOK_GAP.Text = "OK";
            buttonOK_GAP.UseVisualStyleBackColor = true;
            buttonOK_GAP.Click += buttonOK_GAP_Click;
            // 
            // FormAbout_GAP
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 336);
            Controls.Add(buttonOK_GAP);
            Controls.Add(textBox1);
            Controls.Add(pictureBoxMe_GAP);
            Name = "FormAbout_GAP";
            Text = "FormAbout";
            ((System.ComponentModel.ISupportInitialize)pictureBoxMe_GAP).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private PictureBox pictureBoxMe_GAP;
        private Button buttonOK_GAP;
    }
}
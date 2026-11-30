namespace Tyuiu.GilevaAP.Sprint6.Task0.V26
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            textBox2 = new TextBox();
            groupBoxTask_GAP = new GroupBox();
            pictureBoxFormula_GAP = new PictureBox();
            groupBoxVar_GAP = new GroupBox();
            textBoxVarX_GAP = new TextBox();
            groupBoxResult_GAP = new GroupBox();
            textBoxResult_GAP = new TextBox();
            buttonVopros_GAP = new Button();
            buttonDone_GAP = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            labelUslovie_GAP = new Label();
            labelX_GAP = new Label();
            labelResult_GAP = new Label();
            groupBoxTask_GAP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_GAP).BeginInit();
            groupBoxVar_GAP.SuspendLayout();
            groupBoxResult_GAP.SuspendLayout();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(588, 317);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 39);
            textBox2.TabIndex = 1;
            // 
            // groupBoxTask_GAP
            // 
            groupBoxTask_GAP.Controls.Add(labelUslovie_GAP);
            groupBoxTask_GAP.Controls.Add(pictureBoxFormula_GAP);
            groupBoxTask_GAP.Location = new Point(22, 23);
            groupBoxTask_GAP.Name = "groupBoxTask_GAP";
            groupBoxTask_GAP.Size = new Size(766, 182);
            groupBoxTask_GAP.TabIndex = 2;
            groupBoxTask_GAP.TabStop = false;
            groupBoxTask_GAP.Text = "Условие";
            // 
            // pictureBoxFormula_GAP
            // 
            pictureBoxFormula_GAP.Image = (Image)resources.GetObject("pictureBoxFormula_GAP.Image");
            pictureBoxFormula_GAP.Location = new Point(465, 38);
            pictureBoxFormula_GAP.Name = "pictureBoxFormula_GAP";
            pictureBoxFormula_GAP.Size = new Size(281, 123);
            pictureBoxFormula_GAP.TabIndex = 3;
            pictureBoxFormula_GAP.TabStop = false;
            pictureBoxFormula_GAP.Click += pictureBox1_Click;
            // 
            // groupBoxVar_GAP
            // 
            groupBoxVar_GAP.Controls.Add(labelX_GAP);
            groupBoxVar_GAP.Controls.Add(textBoxVarX_GAP);
            groupBoxVar_GAP.Location = new Point(22, 224);
            groupBoxVar_GAP.Name = "groupBoxVar_GAP";
            groupBoxVar_GAP.Size = new Size(402, 122);
            groupBoxVar_GAP.TabIndex = 4;
            groupBoxVar_GAP.TabStop = false;
            groupBoxVar_GAP.Text = "Ввод данных:";
            // 
            // textBoxVarX_GAP
            // 
            textBoxVarX_GAP.Location = new Point(104, 67);
            textBoxVarX_GAP.Name = "textBoxVarX_GAP";
            textBoxVarX_GAP.Size = new Size(200, 39);
            textBoxVarX_GAP.TabIndex = 0;
            textBoxVarX_GAP.KeyPress += textBoxVarX_KeyPress;
            // 
            // groupBoxResult_GAP
            // 
            groupBoxResult_GAP.Controls.Add(labelResult_GAP);
            groupBoxResult_GAP.Controls.Add(textBoxResult_GAP);
            groupBoxResult_GAP.Controls.Add(buttonVopros_GAP);
            groupBoxResult_GAP.Controls.Add(buttonDone_GAP);
            groupBoxResult_GAP.Location = new Point(430, 211);
            groupBoxResult_GAP.Name = "groupBoxResult_GAP";
            groupBoxResult_GAP.Size = new Size(358, 237);
            groupBoxResult_GAP.TabIndex = 5;
            groupBoxResult_GAP.TabStop = false;
            groupBoxResult_GAP.Text = "Вывод данных:";
            groupBoxResult_GAP.Enter += groupBox3_Enter;
            // 
            // textBoxResult_GAP
            // 
            textBoxResult_GAP.Location = new Point(88, 80);
            textBoxResult_GAP.Name = "textBoxResult_GAP";
            textBoxResult_GAP.Size = new Size(200, 39);
            textBoxResult_GAP.TabIndex = 2;
            // 
            // buttonVopros_GAP
            // 
            buttonVopros_GAP.Location = new Point(57, 181);
            buttonVopros_GAP.Name = "buttonVopros_GAP";
            buttonVopros_GAP.Size = new Size(52, 46);
            buttonVopros_GAP.TabIndex = 1;
            buttonVopros_GAP.Text = "?";
            buttonVopros_GAP.UseVisualStyleBackColor = true;
            buttonVopros_GAP.Click += buttonHelp_Click;
            // 
            // buttonDone_GAP
            // 
            buttonDone_GAP.Location = new Point(138, 181);
            buttonDone_GAP.Name = "buttonDone_GAP";
            buttonDone_GAP.Size = new Size(200, 46);
            buttonDone_GAP.TabIndex = 0;
            buttonDone_GAP.Text = "Выполнить";
            buttonDone_GAP.UseVisualStyleBackColor = true;
            buttonDone_GAP.Click += buttonDone_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(32, 32);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // labelUslovie_GAP
            // 
            labelUslovie_GAP.AutoSize = true;
            labelUslovie_GAP.Location = new Point(6, 38);
            labelUslovie_GAP.Name = "labelUslovie_GAP";
            labelUslovie_GAP.Size = new Size(409, 32);
            labelUslovie_GAP.TabIndex = 4;
            labelUslovie_GAP.Text = "Вычислить выражение по формуле";
            // 
            // labelX_GAP
            // 
            labelX_GAP.AutoSize = true;
            labelX_GAP.Location = new Point(104, 32);
            labelX_GAP.Name = "labelX_GAP";
            labelX_GAP.Size = new Size(179, 32);
            labelX_GAP.TabIndex = 1;
            labelX_GAP.Text = "Переменная Х:";
            // 
            // labelResult_GAP
            // 
            labelResult_GAP.AutoSize = true;
            labelResult_GAP.Location = new Point(88, 45);
            labelResult_GAP.Name = "labelResult_GAP";
            labelResult_GAP.Size = new Size(125, 32);
            labelResult_GAP.TabIndex = 3;
            labelResult_GAP.Text = "Результат:";
            labelResult_GAP.Click += label3_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxResult_GAP);
            Controls.Add(groupBoxVar_GAP);
            Controls.Add(groupBoxTask_GAP);
            Controls.Add(textBox2);
            Name = "FormMain";
            Text = "Form1";
            groupBoxTask_GAP.ResumeLayout(false);
            groupBoxTask_GAP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_GAP).EndInit();
            groupBoxVar_GAP.ResumeLayout(false);
            groupBoxVar_GAP.PerformLayout();
            groupBoxResult_GAP.ResumeLayout(false);
            groupBoxResult_GAP.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox2;
        private GroupBox groupBoxTask_GAP;
        private PictureBox pictureBoxFormula_GAP;
        private GroupBox groupBoxVar_GAP;
        private TextBox textBoxVarX_GAP;
        private GroupBox groupBoxResult_GAP;
        private Button buttonVopros_GAP;
        private Button buttonDone_GAP;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox textBoxResult_GAP;
        private Label labelUslovie_GAP;
        private Label labelX_GAP;
        private Label labelResult_GAP;
    }
}

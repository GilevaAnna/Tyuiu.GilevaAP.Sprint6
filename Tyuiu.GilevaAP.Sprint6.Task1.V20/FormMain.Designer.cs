namespace Tyuiu.GilevaAP.Sprint6.Task1.V20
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
            groupBoxUslovie_GAP = new GroupBox();
            textBoxUslovie_GAP = new TextBox();
            label3 = new Label();
            groupBoxStartStop_GAP = new GroupBox();
            labelStop_GAP = new Label();
            labelStart_GAP = new Label();
            textBoxStopStep_GAP = new TextBox();
            textBoxStartStep_GAP = new TextBox();
            groupBoxResult_GAP = new GroupBox();
            textBoxResult_GAP = new TextBox();
            labelResult_GAP = new Label();
            buttonDone_GAP = new Button();
            buttonVopros_GAP = new Button();
            groupBoxUslovie_GAP.SuspendLayout();
            groupBoxStartStop_GAP.SuspendLayout();
            groupBoxResult_GAP.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxUslovie_GAP
            // 
            groupBoxUslovie_GAP.Controls.Add(textBoxUslovie_GAP);
            groupBoxUslovie_GAP.Controls.Add(label3);
            groupBoxUslovie_GAP.Location = new Point(21, 23);
            groupBoxUslovie_GAP.Name = "groupBoxUslovie_GAP";
            groupBoxUslovie_GAP.Size = new Size(769, 432);
            groupBoxUslovie_GAP.TabIndex = 0;
            groupBoxUslovie_GAP.TabStop = false;
            groupBoxUslovie_GAP.Text = "Условие";
            // 
            // textBoxUslovie_GAP
            // 
            textBoxUslovie_GAP.BackColor = SystemColors.MenuBar;
            textBoxUslovie_GAP.Location = new Point(21, 42);
            textBoxUslovie_GAP.Multiline = true;
            textBoxUslovie_GAP.Name = "textBoxUslovie_GAP";
            textBoxUslovie_GAP.Size = new Size(672, 78);
            textBoxUslovie_GAP.TabIndex = 1;
            textBoxUslovie_GAP.Text = "Протабулировать функцию F(x) на заданном  диапозоне. Результат вывести в виде таблицы.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 45);
            label3.Name = "label3";
            label3.Size = new Size(0, 32);
            label3.TabIndex = 0;
            // 
            // groupBoxStartStop_GAP
            // 
            groupBoxStartStop_GAP.Controls.Add(labelStop_GAP);
            groupBoxStartStop_GAP.Controls.Add(labelStart_GAP);
            groupBoxStartStop_GAP.Controls.Add(textBoxStopStep_GAP);
            groupBoxStartStop_GAP.Controls.Add(textBoxStartStep_GAP);
            groupBoxStartStop_GAP.Location = new Point(21, 461);
            groupBoxStartStop_GAP.Name = "groupBoxStartStop_GAP";
            groupBoxStartStop_GAP.Size = new Size(438, 114);
            groupBoxStartStop_GAP.TabIndex = 1;
            groupBoxStartStop_GAP.TabStop = false;
            groupBoxStartStop_GAP.Text = "Ввод данных";
            // 
            // labelStop_GAP
            // 
            labelStop_GAP.AutoSize = true;
            labelStop_GAP.Location = new Point(251, 34);
            labelStop_GAP.Name = "labelStop_GAP";
            labelStop_GAP.Size = new Size(147, 32);
            labelStop_GAP.TabIndex = 3;
            labelStop_GAP.Text = "Конец шага:";
            // 
            // labelStart_GAP
            // 
            labelStart_GAP.AutoSize = true;
            labelStart_GAP.Location = new Point(37, 34);
            labelStart_GAP.Name = "labelStart_GAP";
            labelStart_GAP.Size = new Size(139, 32);
            labelStart_GAP.TabIndex = 2;
            labelStart_GAP.Text = "Старт шага:";
            // 
            // textBoxStopStep_GAP
            // 
            textBoxStopStep_GAP.Location = new Point(225, 69);
            textBoxStopStep_GAP.Name = "textBoxStopStep_GAP";
            textBoxStopStep_GAP.Size = new Size(200, 39);
            textBoxStopStep_GAP.TabIndex = 1;
            // 
            // textBoxStartStep_GAP
            // 
            textBoxStartStep_GAP.Location = new Point(6, 69);
            textBoxStartStep_GAP.Name = "textBoxStartStep_GAP";
            textBoxStartStep_GAP.Size = new Size(200, 39);
            textBoxStartStep_GAP.TabIndex = 0;
            // 
            // groupBoxResult_GAP
            // 
            groupBoxResult_GAP.Controls.Add(textBoxResult_GAP);
            groupBoxResult_GAP.Controls.Add(labelResult_GAP);
            groupBoxResult_GAP.Location = new Point(796, 23);
            groupBoxResult_GAP.Name = "groupBoxResult_GAP";
            groupBoxResult_GAP.Size = new Size(392, 559);
            groupBoxResult_GAP.TabIndex = 2;
            groupBoxResult_GAP.TabStop = false;
            groupBoxResult_GAP.Text = "Вывод данных";
            // 
            // textBoxResult_GAP
            // 
            textBoxResult_GAP.BackColor = SystemColors.Menu;
            textBoxResult_GAP.Font = new Font("Consolas", 9.125F);
            textBoxResult_GAP.Location = new Point(6, 81);
            textBoxResult_GAP.Multiline = true;
            textBoxResult_GAP.Name = "textBoxResult_GAP";
            textBoxResult_GAP.Size = new Size(380, 472);
            textBoxResult_GAP.TabIndex = 1;
            // 
            // labelResult_GAP
            // 
            labelResult_GAP.AutoSize = true;
            labelResult_GAP.Location = new Point(6, 35);
            labelResult_GAP.Name = "labelResult_GAP";
            labelResult_GAP.Size = new Size(125, 32);
            labelResult_GAP.TabIndex = 0;
            labelResult_GAP.Text = "Результат:";
            // 
            // buttonDone_GAP
            // 
            buttonDone_GAP.BackColor = Color.Green;
            buttonDone_GAP.Location = new Point(593, 474);
            buttonDone_GAP.Name = "buttonDone_GAP";
            buttonDone_GAP.Size = new Size(197, 108);
            buttonDone_GAP.TabIndex = 3;
            buttonDone_GAP.Text = "Выполнить";
            buttonDone_GAP.UseVisualStyleBackColor = false;
            buttonDone_GAP.Click += buttonDone_GAP_Click;
            // 
            // buttonVopros_GAP
            // 
            buttonVopros_GAP.BackColor = Color.DodgerBlue;
            buttonVopros_GAP.Location = new Point(465, 474);
            buttonVopros_GAP.Name = "buttonVopros_GAP";
            buttonVopros_GAP.Size = new Size(122, 111);
            buttonVopros_GAP.TabIndex = 4;
            buttonVopros_GAP.Text = "Справка";
            buttonVopros_GAP.UseVisualStyleBackColor = false;
            buttonVopros_GAP.Click += buttonHelp_GAP_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 587);
            Controls.Add(buttonVopros_GAP);
            Controls.Add(buttonDone_GAP);
            Controls.Add(groupBoxResult_GAP);
            Controls.Add(groupBoxStartStop_GAP);
            Controls.Add(groupBoxUslovie_GAP);
            Name = "FormMain";
            Text = "Form1";
            groupBoxUslovie_GAP.ResumeLayout(false);
            groupBoxUslovie_GAP.PerformLayout();
            groupBoxStartStop_GAP.ResumeLayout(false);
            groupBoxStartStop_GAP.PerformLayout();
            groupBoxResult_GAP.ResumeLayout(false);
            groupBoxResult_GAP.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUslovie_GAP;
        private GroupBox groupBoxStartStop_GAP;
        private GroupBox groupBoxResult_GAP;
        private TextBox textBoxStopStep_GAP;
        private TextBox textBoxStartStep_GAP;
        private Button buttonDone_GAP;
        private Button buttonVopros_GAP;
        private Label label3;
        private Label labelStop_GAP;
        private Label labelStart_GAP;
        private Label labelResult_GAP;
        private TextBox textBoxUslovie_GAP;
        private TextBox textBoxResult_GAP;
    }
}

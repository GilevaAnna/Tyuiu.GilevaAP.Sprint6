namespace Tyuiu.GilevaAP.Sprint6.Task2.V16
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
            groupBoxSteps_GAP = new GroupBox();
            labelStop_GAP = new Label();
            labelStart_GAP = new Label();
            textBoxStop_GAP = new TextBox();
            textBoxStart_GAP = new TextBox();
            groupBoxResult_GAP = new GroupBox();
            panelChart_GAP = new Panel();
            labelResult_GAP = new Label();
            dataGridViewFunction_GAP = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            buttonDone_GAP = new Button();
            buttonHelp_GAP = new Button();
            groupBoxUslovie_GAP.SuspendLayout();
            groupBoxSteps_GAP.SuspendLayout();
            groupBoxResult_GAP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_GAP).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUslovie_GAP
            // 
            groupBoxUslovie_GAP.Controls.Add(textBoxUslovie_GAP);
            groupBoxUslovie_GAP.Location = new Point(12, 12);
            groupBoxUslovie_GAP.Name = "groupBoxUslovie_GAP";
            groupBoxUslovie_GAP.Size = new Size(836, 463);
            groupBoxUslovie_GAP.TabIndex = 0;
            groupBoxUslovie_GAP.TabStop = false;
            groupBoxUslovie_GAP.Text = "Условие";
            // 
            // textBoxUslovie_GAP
            // 
            textBoxUslovie_GAP.BackColor = SystemColors.Menu;
            textBoxUslovie_GAP.Location = new Point(21, 38);
            textBoxUslovie_GAP.Multiline = true;
            textBoxUslovie_GAP.Name = "textBoxUslovie_GAP";
            textBoxUslovie_GAP.Size = new Size(654, 78);
            textBoxUslovie_GAP.TabIndex = 0;
            textBoxUslovie_GAP.Text = "Протабулировать функцию F(x) на заданном диапозоне. Результат вывести в DataGridView и посторить график функции.";
            // 
            // groupBoxSteps_GAP
            // 
            groupBoxSteps_GAP.Controls.Add(labelStop_GAP);
            groupBoxSteps_GAP.Controls.Add(labelStart_GAP);
            groupBoxSteps_GAP.Controls.Add(textBoxStop_GAP);
            groupBoxSteps_GAP.Controls.Add(textBoxStart_GAP);
            groupBoxSteps_GAP.Location = new Point(12, 481);
            groupBoxSteps_GAP.Name = "groupBoxSteps_GAP";
            groupBoxSteps_GAP.Size = new Size(442, 145);
            groupBoxSteps_GAP.TabIndex = 1;
            groupBoxSteps_GAP.TabStop = false;
            groupBoxSteps_GAP.Text = "Ввод данных";
            // 
            // labelStop_GAP
            // 
            labelStop_GAP.AutoSize = true;
            labelStop_GAP.Location = new Point(227, 49);
            labelStop_GAP.Name = "labelStop_GAP";
            labelStop_GAP.Size = new Size(131, 32);
            labelStop_GAP.TabIndex = 3;
            labelStop_GAP.Text = "Стоп шага:";
            // 
            // labelStart_GAP
            // 
            labelStart_GAP.AutoSize = true;
            labelStart_GAP.Location = new Point(21, 49);
            labelStart_GAP.Name = "labelStart_GAP";
            labelStart_GAP.Size = new Size(139, 32);
            labelStart_GAP.TabIndex = 2;
            labelStart_GAP.Text = "Старт шага:";
            // 
            // textBoxStop_GAP
            // 
            textBoxStop_GAP.Location = new Point(227, 90);
            textBoxStop_GAP.Name = "textBoxStop_GAP";
            textBoxStop_GAP.Size = new Size(200, 39);
            textBoxStop_GAP.TabIndex = 1;
            textBoxStop_GAP.Text = "5";
            // 
            // textBoxStart_GAP
            // 
            textBoxStart_GAP.Location = new Point(21, 90);
            textBoxStart_GAP.Name = "textBoxStart_GAP";
            textBoxStart_GAP.Size = new Size(200, 39);
            textBoxStart_GAP.TabIndex = 0;
            textBoxStart_GAP.Text = "-5";
            // 
            // groupBoxResult_GAP
            // 
            groupBoxResult_GAP.Controls.Add(panelChart_GAP);
            groupBoxResult_GAP.Controls.Add(labelResult_GAP);
            groupBoxResult_GAP.Controls.Add(dataGridViewFunction_GAP);
            groupBoxResult_GAP.Location = new Point(854, 12);
            groupBoxResult_GAP.Name = "groupBoxResult_GAP";
            groupBoxResult_GAP.Size = new Size(741, 614);
            groupBoxResult_GAP.TabIndex = 2;
            groupBoxResult_GAP.TabStop = false;
            groupBoxResult_GAP.Text = "Вывод данных";
            // 
            // panelChart_GAP
            // 
            panelChart_GAP.Location = new Point(269, 38);
            panelChart_GAP.Name = "panelChart_GAP";
            panelChart_GAP.Size = new Size(472, 570);
            panelChart_GAP.TabIndex = 2;
            // 
            // labelResult_GAP
            // 
            labelResult_GAP.AutoSize = true;
            labelResult_GAP.Location = new Point(17, 38);
            labelResult_GAP.Name = "labelResult_GAP";
            labelResult_GAP.Size = new Size(125, 32);
            labelResult_GAP.TabIndex = 1;
            labelResult_GAP.Text = "Результат:";
            // 
            // dataGridViewFunction_GAP
            // 
            dataGridViewFunction_GAP.AllowUserToAddRows = false;
            dataGridViewFunction_GAP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFunction_GAP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_GAP.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewFunction_GAP.Location = new Point(17, 77);
            dataGridViewFunction_GAP.Name = "dataGridViewFunction_GAP";
            dataGridViewFunction_GAP.RowHeadersVisible = false;
            dataGridViewFunction_GAP.RowHeadersWidth = 82;
            dataGridViewFunction_GAP.Size = new Size(246, 521);
            dataGridViewFunction_GAP.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "X";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "F(x)";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            // 
            // buttonDone_GAP
            // 
            buttonDone_GAP.BackColor = Color.Green;
            buttonDone_GAP.Location = new Point(616, 515);
            buttonDone_GAP.Name = "buttonDone_GAP";
            buttonDone_GAP.Size = new Size(232, 95);
            buttonDone_GAP.TabIndex = 3;
            buttonDone_GAP.Text = "Выполнить";
            buttonDone_GAP.UseVisualStyleBackColor = false;
            buttonDone_GAP.Click += buttonDone_GAP_Click;
            // 
            // buttonHelp_GAP
            // 
            buttonHelp_GAP.BackColor = Color.DodgerBlue;
            buttonHelp_GAP.Location = new Point(460, 515);
            buttonHelp_GAP.Name = "buttonHelp_GAP";
            buttonHelp_GAP.Size = new Size(150, 95);
            buttonHelp_GAP.TabIndex = 4;
            buttonHelp_GAP.Text = "Справка";
            buttonHelp_GAP.UseVisualStyleBackColor = false;
            buttonHelp_GAP.Click += buttonHelp_GAP_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1607, 638);
            Controls.Add(buttonHelp_GAP);
            Controls.Add(buttonDone_GAP);
            Controls.Add(groupBoxResult_GAP);
            Controls.Add(groupBoxSteps_GAP);
            Controls.Add(groupBoxUslovie_GAP);
            Name = "FormMain";
            Text = "Спринт6 | Таск2 | Вариант16 | ГилёваА.П.";
            groupBoxUslovie_GAP.ResumeLayout(false);
            groupBoxUslovie_GAP.PerformLayout();
            groupBoxSteps_GAP.ResumeLayout(false);
            groupBoxSteps_GAP.PerformLayout();
            groupBoxResult_GAP.ResumeLayout(false);
            groupBoxResult_GAP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_GAP).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUslovie_GAP;
        private GroupBox groupBoxSteps_GAP;
        private TextBox textBoxStop_GAP;
        private TextBox textBoxStart_GAP;
        private GroupBox groupBoxResult_GAP;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button buttonDone_GAP;
        private Button buttonHelp_GAP;
        private TextBox textBoxUslovie_GAP;
        private Label labelStop_GAP;
        private Label labelStart_GAP;
        private DataGridView dataGridViewFunction_GAP;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private Label labelResult_GAP;
        private Panel panelChart_GAP;
    }
}

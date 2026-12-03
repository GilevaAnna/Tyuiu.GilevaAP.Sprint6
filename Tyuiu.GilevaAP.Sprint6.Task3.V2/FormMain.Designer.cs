namespace Tyuiu.GilevaAP.Sprint6.Task3.V2
{
    partial class FormMain_GAP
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
            groupBoxResult_GAP = new GroupBox();
            labelResult_GAP = new Label();
            dataGridViewIn_GAP = new DataGridView();
            buttonDone_GAP = new Button();
            buttonHelp_GAP = new Button();
            groupBoxUslovie_GAP.SuspendLayout();
            groupBoxResult_GAP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_GAP).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUslovie_GAP
            // 
            groupBoxUslovie_GAP.Controls.Add(textBoxUslovie_GAP);
            groupBoxUslovie_GAP.Location = new Point(12, 12);
            groupBoxUslovie_GAP.Name = "groupBoxUslovie_GAP";
            groupBoxUslovie_GAP.Size = new Size(314, 426);
            groupBoxUslovie_GAP.TabIndex = 0;
            groupBoxUslovie_GAP.TabStop = false;
            groupBoxUslovie_GAP.Text = "Условие";
            // 
            // textBoxUslovie_GAP
            // 
            textBoxUslovie_GAP.BackColor = SystemColors.Menu;
            textBoxUslovie_GAP.Location = new Point(16, 38);
            textBoxUslovie_GAP.Multiline = true;
            textBoxUslovie_GAP.Name = "textBoxUslovie_GAP";
            textBoxUslovie_GAP.ReadOnly = true;
            textBoxUslovie_GAP.Size = new Size(258, 357);
            textBoxUslovie_GAP.TabIndex = 0;
            textBoxUslovie_GAP.Text = "Дана матрица 5 на 5 -12 -4 -20 5 -5             2 15 1 -20 7                15 -15 2 11 5           -19 -9 16 0 1              17 16 5 12 -8             замени четные числа в первой строке на 0.";
            // 
            // groupBoxResult_GAP
            // 
            groupBoxResult_GAP.Controls.Add(labelResult_GAP);
            groupBoxResult_GAP.Controls.Add(dataGridViewIn_GAP);
            groupBoxResult_GAP.Location = new Point(332, 12);
            groupBoxResult_GAP.Name = "groupBoxResult_GAP";
            groupBoxResult_GAP.Size = new Size(726, 431);
            groupBoxResult_GAP.TabIndex = 1;
            groupBoxResult_GAP.TabStop = false;
            groupBoxResult_GAP.Text = "Вывод данных";
            // 
            // labelResult_GAP
            // 
            labelResult_GAP.AutoSize = true;
            labelResult_GAP.Location = new Point(17, 34);
            labelResult_GAP.Name = "labelResult_GAP";
            labelResult_GAP.Size = new Size(125, 32);
            labelResult_GAP.TabIndex = 3;
            labelResult_GAP.Text = "Результат:";
            // 
            // dataGridViewIn_GAP
            // 
            dataGridViewIn_GAP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_GAP.Location = new Point(17, 69);
            dataGridViewIn_GAP.Name = "dataGridViewIn_GAP";
            dataGridViewIn_GAP.RowHeadersWidth = 82;
            dataGridViewIn_GAP.Size = new Size(428, 356);
            dataGridViewIn_GAP.TabIndex = 2;
            // 
            // buttonDone_GAP
            // 
            buttonDone_GAP.Location = new Point(870, 383);
            buttonDone_GAP.Name = "buttonDone_GAP";
            buttonDone_GAP.Size = new Size(188, 55);
            buttonDone_GAP.TabIndex = 3;
            buttonDone_GAP.Text = "Выполнить";
            buttonDone_GAP.UseVisualStyleBackColor = true;
            buttonDone_GAP.Click += buttonDone_GAP_Click;
            // 
            // buttonHelp_GAP
            // 
            buttonHelp_GAP.Location = new Point(783, 383);
            buttonHelp_GAP.Name = "buttonHelp_GAP";
            buttonHelp_GAP.Size = new Size(71, 55);
            buttonHelp_GAP.TabIndex = 4;
            buttonHelp_GAP.Text = "?";
            buttonHelp_GAP.UseVisualStyleBackColor = true;
            buttonHelp_GAP.Click += buttonHelp_GAP_Click;
            // 
            // FormMain_GAP
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 450);
            Controls.Add(buttonHelp_GAP);
            Controls.Add(buttonDone_GAP);
            Controls.Add(groupBoxResult_GAP);
            Controls.Add(groupBoxUslovie_GAP);
            Name = "FormMain_GAP";
            Text = "Спринт 6 | Таск 3 | Вариант 2 | ГилёваА.П.";
            groupBoxUslovie_GAP.ResumeLayout(false);
            groupBoxUslovie_GAP.PerformLayout();
            groupBoxResult_GAP.ResumeLayout(false);
            groupBoxResult_GAP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_GAP).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUslovie_GAP;
        private GroupBox groupBoxResult_GAP;
        private DataGridView dataGridViewIn_GAP;
        private Button buttonDone_GAP;
        private Button buttonHelp_GAP;
        private TextBox textBoxUslovie_GAP;
        private Label labelResult_GAP;
    }
}

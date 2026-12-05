namespace Tyuiu.GilevaAP.Sprint6.Task5.V12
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
            groupBoxUslovie_GAP = new GroupBox();
            buttonHelp_GAP = new Button();
            buttonOpen_GAP = new Button();
            buttonDone_GAP = new Button();
            textBoxUslovie_GAP = new TextBox();
            groupBoxResult_GAP = new GroupBox();
            chartResult_GAP = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewResult_GAP = new DataGridView();
            groupBoxUslovie_GAP.SuspendLayout();
            groupBoxResult_GAP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_GAP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_GAP).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUslovie_GAP
            // 
            groupBoxUslovie_GAP.Controls.Add(buttonHelp_GAP);
            groupBoxUslovie_GAP.Controls.Add(buttonOpen_GAP);
            groupBoxUslovie_GAP.Controls.Add(buttonDone_GAP);
            groupBoxUslovie_GAP.Controls.Add(textBoxUslovie_GAP);
            groupBoxUslovie_GAP.Location = new Point(12, 12);
            groupBoxUslovie_GAP.Name = "groupBoxUslovie_GAP";
            groupBoxUslovie_GAP.Size = new Size(1205, 152);
            groupBoxUslovie_GAP.TabIndex = 0;
            groupBoxUslovie_GAP.TabStop = false;
            groupBoxUslovie_GAP.Text = "Условие";
            // 
            // buttonHelp_GAP
            // 
            buttonHelp_GAP.BackColor = Color.MediumPurple;
            buttonHelp_GAP.Location = new Point(1049, 38);
            buttonHelp_GAP.Name = "buttonHelp_GAP";
            buttonHelp_GAP.Size = new Size(150, 100);
            buttonHelp_GAP.TabIndex = 3;
            buttonHelp_GAP.Text = "Справка";
            buttonHelp_GAP.UseVisualStyleBackColor = false;
            buttonHelp_GAP.Click += buttonHelp_GAP_Click;
            // 
            // buttonOpen_GAP
            // 
            buttonOpen_GAP.BackColor = Color.Aquamarine;
            buttonOpen_GAP.Location = new Point(896, 38);
            buttonOpen_GAP.Name = "buttonOpen_GAP";
            buttonOpen_GAP.Size = new Size(147, 100);
            buttonOpen_GAP.TabIndex = 2;
            buttonOpen_GAP.Text = "Открыть файл";
            buttonOpen_GAP.UseVisualStyleBackColor = false;
            buttonOpen_GAP.Click += buttonOpen_GAP_Click;
            // 
            // buttonDone_GAP
            // 
            buttonDone_GAP.BackColor = Color.IndianRed;
            buttonDone_GAP.Location = new Point(745, 38);
            buttonDone_GAP.Name = "buttonDone_GAP";
            buttonDone_GAP.Size = new Size(145, 100);
            buttonDone_GAP.TabIndex = 1;
            buttonDone_GAP.Text = "Выполнить";
            buttonDone_GAP.UseVisualStyleBackColor = false;
            buttonDone_GAP.Click += buttonDone_GAP_Click;
            // 
            // textBoxUslovie_GAP
            // 
            textBoxUslovie_GAP.BackColor = SystemColors.MenuBar;
            textBoxUslovie_GAP.Location = new Point(6, 38);
            textBoxUslovie_GAP.Multiline = true;
            textBoxUslovie_GAP.Name = "textBoxUslovie_GAP";
            textBoxUslovie_GAP.Size = new Size(711, 100);
            textBoxUslovie_GAP.TabIndex = 0;
            textBoxUslovie_GAP.Text = "Прочитать данные из файла. Вывести в таблицу числа не кратные 5 и построить диаграму.";
            // 
            // groupBoxResult_GAP
            // 
            groupBoxResult_GAP.Controls.Add(chartResult_GAP);
            groupBoxResult_GAP.Controls.Add(dataGridViewResult_GAP);
            groupBoxResult_GAP.Location = new Point(12, 170);
            groupBoxResult_GAP.Name = "groupBoxResult_GAP";
            groupBoxResult_GAP.Size = new Size(1205, 661);
            groupBoxResult_GAP.TabIndex = 1;
            groupBoxResult_GAP.TabStop = false;
            groupBoxResult_GAP.Text = "Вывод данных";
            // 
            // chartResult_GAP
            // 
            chartArea1.Name = "ChartArea1";
            chartResult_GAP.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartResult_GAP.Legends.Add(legend1);
            chartResult_GAP.Location = new Point(252, 38);
            chartResult_GAP.Name = "chartResult_GAP";
            chartResult_GAP.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SemiTransparent;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartResult_GAP.Series.Add(series1);
            chartResult_GAP.Size = new Size(953, 617);
            chartResult_GAP.TabIndex = 1;
            chartResult_GAP.Text = "chart1";
            // 
            // dataGridViewResult_GAP
            // 
            dataGridViewResult_GAP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_GAP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_GAP.Location = new Point(6, 38);
            dataGridViewResult_GAP.Name = "dataGridViewResult_GAP";
            dataGridViewResult_GAP.RowHeadersVisible = false;
            dataGridViewResult_GAP.RowHeadersWidth = 82;
            dataGridViewResult_GAP.Size = new Size(240, 617);
            dataGridViewResult_GAP.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1229, 843);
            Controls.Add(groupBoxResult_GAP);
            Controls.Add(groupBoxUslovie_GAP);
            Name = "FormMain";
            Text = "Спринт6 | Таск5 | Вариант 12 | Гилёва А. П.";
            groupBoxUslovie_GAP.ResumeLayout(false);
            groupBoxUslovie_GAP.PerformLayout();
            groupBoxResult_GAP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartResult_GAP).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_GAP).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUslovie_GAP;
        private Button buttonHelp_GAP;
        private Button buttonOpen_GAP;
        private Button buttonDone_GAP;
        private TextBox textBoxUslovie_GAP;
        private GroupBox groupBoxResult_GAP;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_GAP;
        private DataGridView dataGridViewResult_GAP;
    }
}

namespace Tyuiu.GilevaAP.Sprint6.Task4.V22;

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
        textBoxStartStep_GAP = new TextBox();
        textBoxStopStep_GAP = new TextBox();
        textBoxUslovie_GAP = new TextBox();
        groupBoxUslovie_GAP = new GroupBox();
        groupBoxResult_GAP = new GroupBox();
        chartResult_GAP = new System.Windows.Forms.DataVisualization.Charting.Chart();
        textBoxResult_GAP = new TextBox();
        buttonSave_GAP = new Button();
        buttonDone_GAP = new Button();
        GroupBoxStartStop_GAP = new GroupBox();
        groupBoxResult_GAP.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)chartResult_GAP).BeginInit();
        GroupBoxStartStop_GAP.SuspendLayout();
        SuspendLayout();
        // 
        // textBoxStartStep_GAP
        // 
        textBoxStartStep_GAP.Location = new Point(6, 63);
        textBoxStartStep_GAP.Name = "textBoxStartStep_GAP";
        textBoxStartStep_GAP.Size = new Size(200, 39);
        textBoxStartStep_GAP.TabIndex = 0;
        textBoxStartStep_GAP.Text = "-5";
        // 
        // textBoxStopStep_GAP
        // 
        textBoxStopStep_GAP.Location = new Point(254, 63);
        textBoxStopStep_GAP.Name = "textBoxStopStep_GAP";
        textBoxStopStep_GAP.Size = new Size(200, 39);
        textBoxStopStep_GAP.TabIndex = 1;
        textBoxStopStep_GAP.Text = "5";
        // 
        // textBoxUslovie_GAP
        // 
        textBoxUslovie_GAP.BackColor = SystemColors.Menu;
        textBoxUslovie_GAP.Location = new Point(27, 50);
        textBoxUslovie_GAP.Multiline = true;
        textBoxUslovie_GAP.Name = "textBoxUslovie_GAP";
        textBoxUslovie_GAP.Size = new Size(865, 94);
        textBoxUslovie_GAP.TabIndex = 2;
        textBoxUslovie_GAP.Text = "Протабулировать функцию F(x) на заданном диапозоне от -5 до 5. Результат вывести в ТехтВох, построить график и сохранить файл";
        // 
        // groupBoxUslovie_GAP
        // 
        groupBoxUslovie_GAP.Location = new Point(21, 12);
        groupBoxUslovie_GAP.Name = "groupBoxUslovie_GAP";
        groupBoxUslovie_GAP.Size = new Size(877, 147);
        groupBoxUslovie_GAP.TabIndex = 3;
        groupBoxUslovie_GAP.TabStop = false;
        groupBoxUslovie_GAP.Text = "Условие";
        // 
        // groupBoxResult_GAP
        // 
        groupBoxResult_GAP.Controls.Add(chartResult_GAP);
        groupBoxResult_GAP.Controls.Add(textBoxResult_GAP);
        groupBoxResult_GAP.Location = new Point(21, 165);
        groupBoxResult_GAP.Name = "groupBoxResult_GAP";
        groupBoxResult_GAP.Size = new Size(1718, 690);
        groupBoxResult_GAP.TabIndex = 4;
        groupBoxResult_GAP.TabStop = false;
        groupBoxResult_GAP.Text = "Вывод";
        // 
        // chartResult_GAP
        // 
        chartArea1.Name = "ChartArea1";
        chartResult_GAP.ChartAreas.Add(chartArea1);
        legend1.Name = "Legend1";
        chartResult_GAP.Legends.Add(legend1);
        chartResult_GAP.Location = new Point(435, 46);
        chartResult_GAP.Name = "chartResult_GAP";
        series1.ChartArea = "ChartArea1";
        series1.Legend = "Legend1";
        series1.Name = "Series1";
        chartResult_GAP.Series.Add(series1);
        chartResult_GAP.Size = new Size(1277, 638);
        chartResult_GAP.TabIndex = 1;
        chartResult_GAP.Text = "График функции F(x)";
        // 
        // textBoxResult_GAP
        // 
        textBoxResult_GAP.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
        textBoxResult_GAP.Location = new Point(6, 44);
        textBoxResult_GAP.Multiline = true;
        textBoxResult_GAP.Name = "textBoxResult_GAP";
        textBoxResult_GAP.ScrollBars = ScrollBars.Vertical;
        textBoxResult_GAP.Size = new Size(423, 640);
        textBoxResult_GAP.TabIndex = 0;
        // 
        // buttonSave_GAP
        // 
        buttonSave_GAP.BackColor = Color.LightSkyBlue;
        buttonSave_GAP.Location = new Point(1558, 36);
        buttonSave_GAP.Name = "buttonSave_GAP";
        buttonSave_GAP.Size = new Size(150, 117);
        buttonSave_GAP.TabIndex = 5;
        buttonSave_GAP.Text = "Сохранить";
        buttonSave_GAP.UseVisualStyleBackColor = false;
        buttonSave_GAP.Click += buttonSave_GAP_Click;
        // 
        // buttonDone_GAP
        // 
        buttonDone_GAP.BackColor = Color.PaleGreen;
        buttonDone_GAP.Location = new Point(1376, 33);
        buttonDone_GAP.Name = "buttonDone_GAP";
        buttonDone_GAP.Size = new Size(150, 120);
        buttonDone_GAP.TabIndex = 6;
        buttonDone_GAP.Text = "Выполнить";
        buttonDone_GAP.UseVisualStyleBackColor = false;
        buttonDone_GAP.Click += buttonDone_GAP_Click;
        // 
        // GroupBoxStartStop_GAP
        // 
        GroupBoxStartStop_GAP.Controls.Add(textBoxStopStep_GAP);
        GroupBoxStartStop_GAP.Controls.Add(textBoxStartStep_GAP);
        GroupBoxStartStop_GAP.Location = new Point(904, 12);
        GroupBoxStartStop_GAP.Name = "GroupBoxStartStop_GAP";
        GroupBoxStartStop_GAP.Size = new Size(835, 147);
        GroupBoxStartStop_GAP.TabIndex = 7;
        GroupBoxStartStop_GAP.TabStop = false;
        GroupBoxStartStop_GAP.Text = "Ввод данных";
        // 
        // FormMain
        // 
        AutoScaleDimensions = new SizeF(13F, 32F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1751, 864);
        Controls.Add(buttonDone_GAP);
        Controls.Add(buttonSave_GAP);
        Controls.Add(groupBoxResult_GAP);
        Controls.Add(textBoxUslovie_GAP);
        Controls.Add(groupBoxUslovie_GAP);
        Controls.Add(GroupBoxStartStop_GAP);
        Name = "FormMain";
        Text = "Спринт 6 | Таск 4 | Вариант 22 | ГилёваА.П.";
        groupBoxResult_GAP.ResumeLayout(false);
        groupBoxResult_GAP.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)chartResult_GAP).EndInit();
        GroupBoxStartStop_GAP.ResumeLayout(false);
        GroupBoxStartStop_GAP.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox textBoxStartStep_GAP;
    private TextBox textBoxStopStep_GAP;
    private TextBox textBoxUslovie_GAP;
    private GroupBox groupBoxUslovie_GAP;
    private GroupBox groupBoxResult_GAP;
    private Button buttonSave_GAP;
    private Button buttonDone_GAP;
    private GroupBox GroupBoxStartStop_GAP;
    private TextBox textBoxResult_GAP;
    private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_GAP;
}

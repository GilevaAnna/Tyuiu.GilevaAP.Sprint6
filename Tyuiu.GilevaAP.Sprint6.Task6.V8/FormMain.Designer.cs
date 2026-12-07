namespace Tyuiu.GilevaAP.Sprint6.Task6.V8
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
            buttonOpenFile_GAP = new Button();
            buttonDone_GAP = new Button();
            groupBoxUslovie_GAP = new GroupBox();
            textBoxUslovie_GAP = new TextBox();
            groupBoxOpen_GAP = new GroupBox();
            textBoxOpen_GAP = new TextBox();
            groupBoxResult_GAP = new GroupBox();
            textBoxResult_GAP = new TextBox();
            buttonHelp_GAP = new Button();
            openFileDialogTask_GAP = new OpenFileDialog();
            toolTip_GAP = new ToolTip(components);
            groupBoxUslovie_GAP.SuspendLayout();
            groupBoxOpen_GAP.SuspendLayout();
            groupBoxResult_GAP.SuspendLayout();
            SuspendLayout();
            // 
            // buttonOpenFile_GAP
            // 
            buttonOpenFile_GAP.BackColor = SystemColors.Control;
            buttonOpenFile_GAP.Image = (Image)resources.GetObject("buttonOpenFile_GAP.Image");
            buttonOpenFile_GAP.Location = new Point(12, 12);
            buttonOpenFile_GAP.Name = "buttonOpenFile_GAP";
            buttonOpenFile_GAP.Size = new Size(137, 110);
            buttonOpenFile_GAP.TabIndex = 0;
            toolTip_GAP.SetToolTip(buttonOpenFile_GAP, " Открыть файл. Выберите нужный файл для обработки");
            buttonOpenFile_GAP.UseVisualStyleBackColor = false;
            buttonOpenFile_GAP.Click += buttonOpenFile_GAP_Click;
            // 
            // buttonDone_GAP
            // 
            buttonDone_GAP.BackColor = SystemColors.Control;
            buttonDone_GAP.Image = Properties.Resources.Screenshot_2026_12_07_195306;
            buttonDone_GAP.Location = new Point(155, 12);
            buttonDone_GAP.Name = "buttonDone_GAP";
            buttonDone_GAP.Size = new Size(135, 110);
            buttonDone_GAP.TabIndex = 1;
            toolTip_GAP.SetToolTip(buttonDone_GAP, " Производит поиск в файле вхождений символов \"z\" и конкатенирует строки в которых находятся эти символы");
            buttonDone_GAP.UseVisualStyleBackColor = false;
            buttonDone_GAP.Click += buttonDone_GAP_Click;
            // 
            // groupBoxUslovie_GAP
            // 
            groupBoxUslovie_GAP.Controls.Add(textBoxUslovie_GAP);
            groupBoxUslovie_GAP.Location = new Point(12, 128);
            groupBoxUslovie_GAP.Name = "groupBoxUslovie_GAP";
            groupBoxUslovie_GAP.Size = new Size(1160, 158);
            groupBoxUslovie_GAP.TabIndex = 2;
            groupBoxUslovie_GAP.TabStop = false;
            groupBoxUslovie_GAP.Text = "Условие";
            // 
            // textBoxUslovie_GAP
            // 
            textBoxUslovie_GAP.Location = new Point(6, 38);
            textBoxUslovie_GAP.Multiline = true;
            textBoxUslovie_GAP.Name = "textBoxUslovie_GAP";
            textBoxUslovie_GAP.Size = new Size(1148, 109);
            textBoxUslovie_GAP.TabIndex = 0;
            textBoxUslovie_GAP.Text = resources.GetString("textBoxUslovie_GAP.Text");
            // 
            // groupBoxOpen_GAP
            // 
            groupBoxOpen_GAP.Controls.Add(textBoxOpen_GAP);
            groupBoxOpen_GAP.Location = new Point(12, 281);
            groupBoxOpen_GAP.Name = "groupBoxOpen_GAP";
            groupBoxOpen_GAP.Size = new Size(568, 406);
            groupBoxOpen_GAP.TabIndex = 0;
            groupBoxOpen_GAP.TabStop = false;
            groupBoxOpen_GAP.Text = "Ввод";
            // 
            // textBoxOpen_GAP
            // 
            textBoxOpen_GAP.Location = new Point(6, 38);
            textBoxOpen_GAP.Multiline = true;
            textBoxOpen_GAP.Name = "textBoxOpen_GAP";
            textBoxOpen_GAP.ScrollBars = ScrollBars.Vertical;
            textBoxOpen_GAP.Size = new Size(558, 362);
            textBoxOpen_GAP.TabIndex = 0;
            // 
            // groupBoxResult_GAP
            // 
            groupBoxResult_GAP.Controls.Add(textBoxResult_GAP);
            groupBoxResult_GAP.Location = new Point(586, 281);
            groupBoxResult_GAP.Name = "groupBoxResult_GAP";
            groupBoxResult_GAP.Size = new Size(586, 406);
            groupBoxResult_GAP.TabIndex = 3;
            groupBoxResult_GAP.TabStop = false;
            groupBoxResult_GAP.Text = "Вывод";
            // 
            // textBoxResult_GAP
            // 
            textBoxResult_GAP.Location = new Point(0, 38);
            textBoxResult_GAP.Multiline = true;
            textBoxResult_GAP.Name = "textBoxResult_GAP";
            textBoxResult_GAP.ScrollBars = ScrollBars.Vertical;
            textBoxResult_GAP.Size = new Size(584, 362);
            textBoxResult_GAP.TabIndex = 0;
            // 
            // buttonHelp_GAP
            // 
            buttonHelp_GAP.BackColor = SystemColors.Control;
            buttonHelp_GAP.Image = Properties.Resources.Screenshot_2026_12_07_195315;
            buttonHelp_GAP.Location = new Point(1038, 12);
            buttonHelp_GAP.Name = "buttonHelp_GAP";
            buttonHelp_GAP.Size = new Size(134, 110);
            buttonHelp_GAP.TabIndex = 4;
            toolTip_GAP.SetToolTip(buttonHelp_GAP, "Информация о программе");
            buttonHelp_GAP.UseVisualStyleBackColor = false;
            buttonHelp_GAP.Click += buttonHelp_GAP_Click;
            // 
            // openFileDialogTask_GAP
            // 
            openFileDialogTask_GAP.FileName = "openFileDialogTask";
            // 
            // toolTip_GAP
            // 
            toolTip_GAP.ToolTipIcon = ToolTipIcon.Info;
            toolTip_GAP.ToolTipTitle = " Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 699);
            Controls.Add(groupBoxOpen_GAP);
            Controls.Add(buttonHelp_GAP);
            Controls.Add(groupBoxResult_GAP);
            Controls.Add(buttonDone_GAP);
            Controls.Add(buttonOpenFile_GAP);
            Controls.Add(groupBoxUslovie_GAP);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 6 | Вариант8 | Гилёва А. П.";
            groupBoxUslovie_GAP.ResumeLayout(false);
            groupBoxUslovie_GAP.PerformLayout();
            groupBoxOpen_GAP.ResumeLayout(false);
            groupBoxOpen_GAP.PerformLayout();
            groupBoxResult_GAP.ResumeLayout(false);
            groupBoxResult_GAP.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpenFile_GAP;
        private Button buttonDone_GAP;
        private GroupBox groupBoxUslovie_GAP;
        private GroupBox groupBoxOpen_GAP;
        private GroupBox groupBoxResult_GAP;
        private Button buttonHelp_GAP;
        private TextBox textBoxUslovie_GAP;
        private TextBox textBoxOpen_GAP;
        private TextBox textBoxResult_GAP;
        private OpenFileDialog openFileDialogTask_GAP;
        private ToolTip toolTip_GAP;
    }
}

namespace Tyuiu.GilevaAP.Sprint6.Task7.V27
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
            buttonSaveFile_GAP = new Button();
            buttonHelp_GAP = new Button();
            groupBoxUslovie_GAP = new GroupBox();
            textBoxUslovie_GAP = new TextBox();
            groupBoxInPut_GAP = new GroupBox();
            dataGridViewIn_GAP = new DataGridView();
            groupBoxResult_GAP = new GroupBox();
            dataGridViewOut_GAP = new DataGridView();
            openFileDialogTask_GAP = new OpenFileDialog();
            toolTipButton_GAP = new ToolTip(components);
            saveFileDialogMatrix_GAP = new SaveFileDialog();
            groupBoxUslovie_GAP.SuspendLayout();
            groupBoxInPut_GAP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_GAP).BeginInit();
            groupBoxResult_GAP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_GAP).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile_GAP
            // 
            buttonOpenFile_GAP.BackColor = SystemColors.Control;
            buttonOpenFile_GAP.Image = Properties.Resources.Screenshot_2026_12_08_193809;
            buttonOpenFile_GAP.Location = new Point(12, 12);
            buttonOpenFile_GAP.Name = "buttonOpenFile_GAP";
            buttonOpenFile_GAP.Size = new Size(150, 115);
            buttonOpenFile_GAP.TabIndex = 0;
            toolTipButton_GAP.SetToolTip(buttonOpenFile_GAP, "Открытие файла");
            buttonOpenFile_GAP.UseVisualStyleBackColor = false;
            buttonOpenFile_GAP.Click += buttonOpenFile_GAP_Click;
            // 
            // buttonDone_GAP
            // 
            buttonDone_GAP.BackColor = SystemColors.Control;
            buttonDone_GAP.Image = Properties.Resources.Screenshot_2026_12_08_193817;
            buttonDone_GAP.Location = new Point(168, 12);
            buttonDone_GAP.Name = "buttonDone_GAP";
            buttonDone_GAP.Size = new Size(150, 115);
            buttonDone_GAP.TabIndex = 1;
            toolTipButton_GAP.SetToolTip(buttonDone_GAP, "Извличение из файла информации");
            buttonDone_GAP.UseVisualStyleBackColor = false;
            buttonDone_GAP.Click += buttonDone_GAP_Click;
            // 
            // buttonSaveFile_GAP
            // 
            buttonSaveFile_GAP.BackColor = SystemColors.Control;
            buttonSaveFile_GAP.Image = Properties.Resources.Screenshot_2026_12_08_193825;
            buttonSaveFile_GAP.Location = new Point(324, 12);
            buttonSaveFile_GAP.Name = "buttonSaveFile_GAP";
            buttonSaveFile_GAP.Size = new Size(150, 115);
            buttonSaveFile_GAP.TabIndex = 2;
            toolTipButton_GAP.SetToolTip(buttonSaveFile_GAP, "Сохранение файла на компьютер");
            buttonSaveFile_GAP.UseVisualStyleBackColor = false;
            buttonSaveFile_GAP.Click += buttonSaveFile_GAP_Click;
            // 
            // buttonHelp_GAP
            // 
            buttonHelp_GAP.BackColor = SystemColors.Control;
            buttonHelp_GAP.Image = Properties.Resources.Screenshot_2026_12_08_193833;
            buttonHelp_GAP.Location = new Point(1505, 12);
            buttonHelp_GAP.Name = "buttonHelp_GAP";
            buttonHelp_GAP.Size = new Size(150, 115);
            buttonHelp_GAP.TabIndex = 3;
            toolTipButton_GAP.SetToolTip(buttonHelp_GAP, "Информация о программе");
            buttonHelp_GAP.UseVisualStyleBackColor = false;
            buttonHelp_GAP.Click += buttonHelp_GAP_Click;
            // 
            // groupBoxUslovie_GAP
            // 
            groupBoxUslovie_GAP.Controls.Add(textBoxUslovie_GAP);
            groupBoxUslovie_GAP.Location = new Point(12, 133);
            groupBoxUslovie_GAP.Name = "groupBoxUslovie_GAP";
            groupBoxUslovie_GAP.Size = new Size(1643, 167);
            groupBoxUslovie_GAP.TabIndex = 4;
            groupBoxUslovie_GAP.TabStop = false;
            groupBoxUslovie_GAP.Text = "Условие";
            // 
            // textBoxUslovie_GAP
            // 
            textBoxUslovie_GAP.BackColor = SystemColors.Control;
            textBoxUslovie_GAP.Location = new Point(6, 38);
            textBoxUslovie_GAP.Multiline = true;
            textBoxUslovie_GAP.Name = "textBoxUslovie_GAP";
            textBoxUslovie_GAP.Size = new Size(1631, 123);
            textBoxUslovie_GAP.TabIndex = 0;
            textBoxUslovie_GAP.Text = resources.GetString("textBoxUslovie_GAP.Text");
            // 
            // groupBoxInPut_GAP
            // 
            groupBoxInPut_GAP.Controls.Add(dataGridViewIn_GAP);
            groupBoxInPut_GAP.Location = new Point(12, 306);
            groupBoxInPut_GAP.Name = "groupBoxInPut_GAP";
            groupBoxInPut_GAP.Size = new Size(829, 439);
            groupBoxInPut_GAP.TabIndex = 5;
            groupBoxInPut_GAP.TabStop = false;
            groupBoxInPut_GAP.Text = "Ввод";
            // 
            // dataGridViewIn_GAP
            // 
            dataGridViewIn_GAP.AllowUserToAddRows = false;
            dataGridViewIn_GAP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_GAP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_GAP.Location = new Point(6, 38);
            dataGridViewIn_GAP.Name = "dataGridViewIn_GAP";
            dataGridViewIn_GAP.RowHeadersVisible = false;
            dataGridViewIn_GAP.RowHeadersWidth = 82;
            dataGridViewIn_GAP.Size = new Size(817, 395);
            dataGridViewIn_GAP.TabIndex = 0;
            // 
            // groupBoxResult_GAP
            // 
            groupBoxResult_GAP.Controls.Add(dataGridViewOut_GAP);
            groupBoxResult_GAP.Location = new Point(864, 306);
            groupBoxResult_GAP.Name = "groupBoxResult_GAP";
            groupBoxResult_GAP.Size = new Size(791, 439);
            groupBoxResult_GAP.TabIndex = 6;
            groupBoxResult_GAP.TabStop = false;
            groupBoxResult_GAP.Text = "Вывод";
            // 
            // dataGridViewOut_GAP
            // 
            dataGridViewOut_GAP.AllowUserToAddRows = false;
            dataGridViewOut_GAP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_GAP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_GAP.Location = new Point(6, 38);
            dataGridViewOut_GAP.Name = "dataGridViewOut_GAP";
            dataGridViewOut_GAP.RowHeadersVisible = false;
            dataGridViewOut_GAP.RowHeadersWidth = 82;
            dataGridViewOut_GAP.Size = new Size(785, 385);
            dataGridViewOut_GAP.TabIndex = 0;
            // 
            // openFileDialogTask_GAP
            // 
            openFileDialogTask_GAP.FileName = "openFileDialogTask";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1667, 757);
            Controls.Add(groupBoxResult_GAP);
            Controls.Add(groupBoxInPut_GAP);
            Controls.Add(groupBoxUslovie_GAP);
            Controls.Add(buttonHelp_GAP);
            Controls.Add(buttonSaveFile_GAP);
            Controls.Add(buttonDone_GAP);
            Controls.Add(buttonOpenFile_GAP);
            Name = "FormMain";
            Text = "Form1";
            groupBoxUslovie_GAP.ResumeLayout(false);
            groupBoxUslovie_GAP.PerformLayout();
            groupBoxInPut_GAP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_GAP).EndInit();
            groupBoxResult_GAP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_GAP).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpenFile_GAP;
        private Button buttonDone_GAP;
        private Button buttonSaveFile_GAP;
        private Button buttonHelp_GAP;
        private GroupBox groupBoxUslovie_GAP;
        private GroupBox groupBoxInPut_GAP;
        private DataGridView dataGridViewIn_GAP;
        private GroupBox groupBoxResult_GAP;
        private DataGridView dataGridViewOut_GAP;
        private TextBox textBoxUslovie_GAP;
        private OpenFileDialog openFileDialogTask_GAP;
        private ToolTip toolTipButton_GAP;
        private SaveFileDialog saveFileDialogMatrix_GAP;
    }
}

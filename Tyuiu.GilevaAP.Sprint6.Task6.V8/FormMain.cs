using System.IO;
using System.Windows.Forms;
using Tyuiu.GilevaAP.Sprint6.Task6.V8.Lib;
namespace Tyuiu.GilevaAP.Sprint6.Task6.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            buttonDone_GAP.Enabled = false;
        }
        string openFilePath;
        DataService ds = new DataService();
        private void buttonOpenFile_GAP_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_GAP.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_GAP.FileName;
                
                textBoxOpen_GAP.Text = File.ReadAllText(openFilePath);
                groupBoxOpen_GAP.Text = groupBoxOpen_GAP.Text + " " + openFileDialogTask_GAP.FileName;
                buttonDone_GAP.Enabled = true;
            }
        }
        private void buttonDone_GAP_Click( object sender, EventArgs e )
        {
            textBoxResult_GAP.Text = ds.CollectTextFromFile( openFilePath );
        }
        private void buttonHelp_GAP_Click( Object sender, EventArgs e )
        {
            FormAbout_GAP formAbout = new FormAbout_GAP();
            formAbout.ShowDialog();
        }
    }
}

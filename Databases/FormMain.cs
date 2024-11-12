using Databases.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Databases
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = MessageBox.Show("Вы хотите закрыть программу?",
            "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Question) !=
            DialogResult.Yes;
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Settings.Default.Save();
        }

        private void AboutProgramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("©ТУСУР, КСУП, Трещагина Александра Владимировна, группа 572-3, 2024 г.", "О программе",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void PremisesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPremisesList.PremisesForm.ShowForm();

        }

        private void WorkersToolStripButton_Click(object sender, EventArgs e)
        {
            FormWorkersList.WorkersForm.ShowForm();
        }

        private void ClientsToolStripButton_Click(object sender, EventArgs e)
        {
            FormClientsList.ClientsForm.ShowForm();
        }

        private void RequirementsToolStripButton_Click(object sender, EventArgs e)
        {
            FormRequirementsList.RequirementsForm.ShowForm();
        }

        private void запросыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSQL.SQLForm.ShowForm();
            //Form1.Formfirst.ShowForm();
        }
    }
}

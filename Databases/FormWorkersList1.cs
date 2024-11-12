using Databases.realEststeDaleDataSetTableAdapters;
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
    public partial class FormWorkersList1 : Form
    {
        public FormWorkersList1()
        {
            InitializeComponent();
        }

        private void персоналBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.персоналBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.realEststeDaleDataSet);

        }

        private void Form1WorkersList_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Требования". При необходимости она может быть перемещена или удалена.
            this.требованияTableAdapter.Fill(this.realEststeDaleDataSet.Требования);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Помещения". При необходимости она может быть перемещена или удалена.
            this.помещенияTableAdapter.Fill(this.realEststeDaleDataSet.Помещения);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Продажи". При необходимости она может быть перемещена или удалена.
            this.продажиTableAdapter.Fill(this.realEststeDaleDataSet.Продажи);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Персонал". При необходимости она может быть перемещена или удалена.
            this.персоналTableAdapter.Fill(this.realEststeDaleDataSet.Персонал);

        }

        private static FormWorkersList1 _form;

        public static FormWorkersList1 WorkersForm
        {
            get
            {
                if (_form == null || _form.IsDisposed)
                {
                    _form = new FormWorkersList1();
                }

                return _form;
            }
        }
        public void ShowForm()
        {
            Show();
            Activate();
        }

        private void SalesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.продажиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.realEststeDaleDataSet);
        }

        string GetSelectedFieldName()
        {
            return продажиDataGridView.Columns[продажиDataGridView.CurrentCell.ColumnIndex].DataPropertyName;
        }

        private void продажиDataGridView_CellClick(object sender,DataGridViewCellEventArgs e)
        {
            if (String.Compare(GetSelectedFieldName(), "О помещении", false) ==0)
            {
                int idPremiseCurrent = -1;
                int.TryParse((((DataRowView)продажиBindingSource.Current)["ID помещения"]).ToString(), out idPremiseCurrent);
                int idPremise = FormPremisesList1.PremisesForm.ShowSelectForm(idPremiseCurrent);
                MessageBox.Show("ID помещения=" + idPremiseCurrent.ToString());
                ((DataRowView)продажиBindingSource.Current)["ID помещения"] = idPremise;
                продажиBindingSource.EndEdit();
                продажиTableAdapter.Update(this.realEststeDaleDataSet);    
                помещенияTableAdapter.Fill(this.realEststeDaleDataSet.Помещения);
            }

            //if (String.Compare(GetSelectedFieldName(), "О требованиях", false) == 0)
            //{
            //    int idRequirementsCurrent = -1;
            //    int.TryParse((((DataRowView)продажиBindingSource.Current)["ID требований"]).ToString(), out idRequirementsCurrent);
            //    //int idRequirement = FormRequirementsList1.RequirementsForm.ShowSelectForm(idRequirementsCurrent);
            //    MessageBox.Show("ID требований=" + idRequirementsCurrent.ToString());
            //    ((DataRowView)продажиBindingSource.Current)["ID требований"] = idRequirement;
            //    продажиBindingSource.EndEdit();
            //    продажиTableAdapter.Update(this.realEststeDaleDataSet);
            //    требованияTableAdapter.Fill(this.realEststeDaleDataSet.Требования);
            //}
        }

    }
}

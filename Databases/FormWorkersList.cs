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
    public partial class FormWorkersList : Form
    {
        public FormWorkersList()
        {
            InitializeComponent();
        }

        private void сотрудникиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.сотрудникиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.realEstateSaleDataSet);

        }

        private void FormWorkersList_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Требования". При необходимости она может быть перемещена или удалена.
            //this.требованияTableAdapter.Fill(this.realEstateSaleDataSet.Требования);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Помещения". При необходимости она может быть перемещена или удалена.
            //this.помещенияTableAdapter.Fill(this.realEstateSaleDataSet.Помещения);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Продажи". При необходимости она может быть перемещена или удалена.
            this.продажиTableAdapter.Fill(this.realEstateSaleDataSet.Продажи);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Персонал". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this.realEstateSaleDataSet.Сотрудники);

        }

        private static FormWorkersList _form;

        public static FormWorkersList WorkersForm
        {
            get
            {
                if (_form == null || _form.IsDisposed)
                {
                    _form = new FormWorkersList();
                }

                return _form;
            }
        }
        public void ShowForm()
        {
            Show();
            Activate();
        }

        private void продажиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.продажиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.realEstateSaleDataSet);
        }

        string GetSelectedFieldName()
        {
            return продажиDataGridView.Columns[продажиDataGridView.CurrentCell.ColumnIndex].DataPropertyName;
        }

        private void продажиDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (String.Compare(GetSelectedFieldName(), "О помещении", false) == 0)
            {
                int idPremiseCurrent = -1;
                int.TryParse((((DataRowView)продажиBindingSource.Current)["ID помещения"]).ToString(), out idPremiseCurrent);
                int idPremise = FormPremisesList.PremisesForm.ShowSelectForm(idPremiseCurrent);
                MessageBox.Show("ID помещения=" + idPremiseCurrent.ToString());
                ((DataRowView)продажиBindingSource.Current)["ID помещения"] = idPremise;
                продажиBindingSource.EndEdit();
                продажиTableAdapter.Update(this.realEstateSaleDataSet);
                //помещенияTableAdapter.Fill(this.realEstateSaleDataSet.Помещения);
            }

            if (String.Compare(GetSelectedFieldName(), "О требованиях", false) == 0)
            {
                int idRequirementsCurrent = -1;
                int.TryParse((((DataRowView)продажиBindingSource.Current)["ID требований"]).ToString(), out idRequirementsCurrent);
                int idRequirement = FormRequirementsList.RequirementsForm.ShowSelectForm(idRequirementsCurrent);
                MessageBox.Show("ID требований=" + idRequirementsCurrent.ToString());
                ((DataRowView)продажиBindingSource.Current)["ID требований"] = idRequirement;
                продажиBindingSource.EndEdit();
                продажиTableAdapter.Update(this.realEstateSaleDataSet);
                //требованияTableAdapter.Fill(this.realEstateSaleDataSet.Требования);
            }
        }

    }
}


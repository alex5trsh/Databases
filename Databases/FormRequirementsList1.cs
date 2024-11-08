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
    public partial class FormRequirementsList1 : Form
    {
        public FormRequirementsList1()
        {
            InitializeComponent();
        }

        private static FormRequirementsList1 _form;

        public static FormRequirementsList1 RequirementsForm
        {
            get
            {
                if (_form == null || _form.IsDisposed)
                {
                    _form = new FormRequirementsList1();
                }

                return _form;
            }
        }

        public void ShowForm()
        {
            требованияBindingSource.Position = 0;
            Show();
            Activate();
        }

        private void требованияBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.требованияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.realEststeDaleDataSet);

        }

        private void FormRequirementsList_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Требования". При необходимости она может быть перемещена или удалена.
            this.требованияTableAdapter.Fill(this.realEststeDaleDataSet.Требования);

        }

        private void BuyerButton_Click(object sender, EventArgs e)
        {
            int id = -1;
            if (((DataRowView)требованияBindingSource.Current)["ID покупателя"].ToString() != "")
            {
                id = (int)(((DataRowView)требованияBindingSource.Current)["ID покупателя"]);
            }
            id = FormClientsList1.ClientsForm.ShowSelectForm(id);
            if (id >= 0)
            {
                MessageBox.Show(id.ToString());
                ((DataRowView)требованияBindingSource.Current)["ID покупателя"] = id;
                требованияBindingSource.EndEdit();
            }

        }

        int idCurrent = -1;

        public int ShowSelectForm(int idRequirements)
        {
            idCurrent = idRequirements;
            ShowDialog();

            return (int)((DataRowView)требованияBindingSource.Current)["ID требований"];
        }

        private void FormPremisesList_Shown(object sender, EventArgs e)
        {
            требованияBindingSource.Position = требованияBindingSource.Find("ID требований", idCurrent);
        }
    }
}

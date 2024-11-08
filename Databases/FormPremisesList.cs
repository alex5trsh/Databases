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
    public partial class FormPremisesList : Form
    {
        public FormPremisesList()
        {
            InitializeComponent();
        }

        private void помещенияBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.помещенияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.realEstateSaleDataSet);

        }

        private void FormPremisesList_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEstateSaleDataSet.Помещения". При необходимости она может быть перемещена или удалена.
            this.помещенияTableAdapter.Fill(this.realEstateSaleDataSet.Помещения);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Клиенты". При необходимости она может быть перемещена или удалена.
            //this.клиентыTableAdapter.Fill(this.realEstateSaleDataSet.Клиенты);

        }

        private static FormPremisesList _form;

        public static FormPremisesList PremisesForm
        {
            get
            {
                if (_form == null || _form.IsDisposed)
                {
                    _form = new FormPremisesList();
                }

                return _form;
            }
        }

        public void ShowForm()
        {
            помещенияBindingSource.Position = 0;
            Show();
            Activate();
        }

        private void premisesBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.помещенияBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.realEstateSaleDataSet);
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Ошибка", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }

        }

        string fileImage = "";
        private void buttonOpenPhoto_Click(object sender, EventArgs e)
        {
            openFileDialogPhoto.Title = "Укажите файл для фото";
            if (openFileDialogPhoto.ShowDialog() == DialogResult.OK)
            {
                fileImage = openFileDialogPhoto.FileName;
                PhotoPictureBox.Image = new Bitmap(openFileDialogPhoto.FileName);
            }
            else fileImage = "";
        }

        private void buttonOwner_Click(object sender, EventArgs e)
        {
            int id = -1;
            if (((DataRowView)помещенияBindingSource.Current)["ID владельца"].ToString() != "")
            {
                id = (int)(((DataRowView)помещенияBindingSource.Current)["ID владельца"]);
            }
            id = FormClientsList1.ClientsForm.ShowSelectForm(id);
            if (id >= 0)
            {
                MessageBox.Show(id.ToString());
                ((DataRowView)помещенияBindingSource.Current)["ID владельца"] = id;
                помещенияBindingSource.EndEdit();
                //клиентыTableAdapter.Fill(this.realEstateSaleDataSet.Клиенты);
            }
        }

        int idCurrent = -1;

        public int ShowSelectForm(int idPremise)
        {
            idCurrent = idPremise;
            ShowDialog();

            return (int)((DataRowView)помещенияBindingSource.Current)["ID помещения"];
        }

        private void FormPremisesList_Shown(object sender, EventArgs e)
        {
            помещенияBindingSource.Position = помещенияBindingSource.Find("ID помещения", idCurrent);
        }
    }
}

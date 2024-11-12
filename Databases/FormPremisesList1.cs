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
    public partial class FormPremisesList1 : Form
    {
        public FormPremisesList1()
        {
            InitializeComponent();
        }

        private void помещенияBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.premisesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.realEststeDaleDataSet);

        }

        private void FormPremisesList1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEstateSaleDataSet.Помещения". При необходимости она может быть перемещена или удалена.
            this.помещенияTableAdapter1.Fill(this.realEstateSaleDataSet.Помещения);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Клиенты". При необходимости она может быть перемещена или удалена.
            this.клиентыTableAdapter.Fill(this.realEststeDaleDataSet.Клиенты);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Помещения". При необходимости она может быть перемещена или удалена.
            this.помещенияTableAdapter.Fill(this.realEststeDaleDataSet.Помещения);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Помещения". При необходимости она может быть перемещена или удалена.
            this.помещенияTableAdapter.Fill(this.realEststeDaleDataSet.Помещения);

        }

        private static FormPremisesList1 _form;

        public static FormPremisesList1 PremisesForm
        {
            get
            {
                if (_form == null || _form.IsDisposed)
                {
                    _form = new FormPremisesList1();
                }

                return _form;
            }
        }

        public void ShowForm1()
        {
            premisesBindingSource.Position = 0;
            Show();
            Activate();
        }

        private void premisesBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.premisesBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.realEststeDaleDataSet);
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

            openFileDialogPhoto1.Title = "Укажите файл для фото";
            if (openFileDialogPhoto1.ShowDialog() == DialogResult.OK)
            {
                fileImage = openFileDialogPhoto1.FileName;
                PhotoPictureBox1.Image = new
                Bitmap(openFileDialogPhoto1.FileName);
            }
            else fileImage = "";
        }

        private void buttonOwner_Click(object sender, EventArgs e)
        {
            //int id = -1;
            //if (((DataRowView)premisesBindingSource.Current)["ID владельца"].ToString() != "")
            //{
            //    id = (int)(((DataRowView)premisesBindingSource.Current)["ID владельца"]);
            //}
            //id = FormClientsList1.ClientsForm.ShowSelectForm(id);
            //if (id >= 0)
            //{
            //    MessageBox.Show(id.ToString());
            //    ((DataRowView)premisesBindingSource.Current)["ID владельца"] = id;
            //    premisesBindingSource.EndEdit();
            //    клиентыTableAdapter.Fill(this.realEststeDaleDataSet.Клиенты);
            //}
        }

        int idCurrent = -1;

        public int ShowSelectForm(int idPremise)
        {
            idCurrent = idPremise;
            ShowDialog();

            return (int)((DataRowView)premisesBindingSource.Current)["ID помещения"];
        }

        private void FormPremisesList_Shown(object sender, EventArgs e)
        {
            premisesBindingSource.Position =premisesBindingSource.Find("ID помещения", idCurrent);
        }
    }
}

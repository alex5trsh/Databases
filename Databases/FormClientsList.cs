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
    public partial class FormClientsList : Form
    {
        public FormClientsList()
        {
            InitializeComponent();
        }

        private static FormClientsList _form;

        public static FormClientsList ClientsForm
        {
            get
            {
                if (_form == null || _form.IsDisposed)
                {
                    _form = new FormClientsList();
                }

                return _form;
            }
        }

        public void ShowForm()
        {
            toolStripButtonOK.Visible = false;
            клиентыBindingSource.Position = 0;
            Show();
            Activate();
        }

        private void клиентыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
                this.Validate();
                this.клиентыBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.realEstateSaleDataSet);
        }

        string GetSelectedFieldName()
        {
            return ClientsDataGridView.Columns[ClientsDataGridView.CurrentCell.ColumnIndex]
                .DataPropertyName;
        }

        private void toolStripButtonFind_Click(object sender, EventArgs e)
        {
            if (toolStripTextBoxFind.Text == "")
            {
                MessageBox.Show("Вы ничего не задали", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int indexPos;
            try
            {
                indexPos = клиентыBindingSource.Find(GetSelectedFieldName(), toolStripTextBoxFind.Text);
            }
            catch (Exception err)
            {
                MessageBox.Show("Ошибка поиска \n" + err.Message);
                return;
            }
            if (indexPos > -1)
                клиентыBindingSource.Position = indexPos;
            else
            {
                MessageBox.Show("Таких клиентов нет", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                клиентыBindingSource.Position = 0;
            }

        }

        private void FormClientsList_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "realEststeDaleDataSet.Клиенты". При необходимости она может быть перемещена или удалена.
            this.клиентыTableAdapter.Fill(this.realEstateSaleDataSet.Клиенты);

        }

        private void checkBoxFind_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxFind.Checked)
            {
                if (toolStripTextBoxFind.Text == "")
                    MessageBox.Show("Вы ничего не задали", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    try
                    {
                        клиентыBindingSource.Filter = GetSelectedFieldName() + "='" + toolStripTextBoxFind.Text + "'";
                    }
                    catch (Exception err)
                    {
                        MessageBox.Show("Ошибка фильтрации \n" + err.Message);
                    }
            }
            else
            {
                клиентыBindingSource.Filter = "";
            }
            if (клиентыBindingSource.Count == 0)
            {
                MessageBox.Show("Нет таких");
                клиентыBindingSource.Filter = "";
                checkBoxFind.Checked = false;
            }
        }

        private void toolStripButtonOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        int idCurrent = -1;
        public int ShowSelectForm(int id)
        {
            toolStripButtonOK.Visible = true;
            idCurrent = id;
            if (ShowDialog() == DialogResult.OK)
            {
                return (int)((DataRowView)клиентыBindingSource.Current)["ID клиента"];
            }
            else
            {
                return -1;
            }
        }

        private void FormClientsList_Shown(object sender, EventArgs e)
        {
            клиентыBindingSource.Position = клиентыBindingSource.Find("ID клиента", idCurrent);
        }
    }
}

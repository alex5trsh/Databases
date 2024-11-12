using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Data.Common;

namespace Databases
{
    public partial class FormSQL : Form
    {
        public FormSQL()
        {
            InitializeComponent();
        }

        private static FormSQL _form;
        public static FormSQL SQLForm
        {
            get
            {
                if (_form == null || _form.IsDisposed)
                {
                    _form = new FormSQL();
                }

                return _form;
            }
        }

        public void ShowForm()
        {
            Show();
            Activate();
        }


        //объявляем метод, на вход подаем строку запроса, а возвращаем объект DataTable
        DataTable FillDataGridView(string sqlSelect)
        {
            //Создаем объект connection класса SqlConnection для соединения с БД
            //CafeConnectionString – строка описания соединения с источником данных
            SqlConnection connection = new
            SqlConnection(Properties.Settings.Default.realEstateSaleConnectionString);
            //Создаем объект command для SQL команды
            SqlCommand command = connection.CreateCommand();
            //Заносим текст SQL запроса через параметр sqlSelect
            command.CommandText = sqlSelect;
            //Создаем объект adapter класса SqlDataAdapter
            SqlDataAdapter adapter = new SqlDataAdapter();
            //Задаем адаптеру нужную команду, в данном случае команду Select
            adapter.SelectCommand = command;
            //Создаем объект table для последующего отображения результата запроса
            DataTable table = new DataTable();
            //заполним набор данных результатом запроса
            adapter.Fill(table);
            return table;
        }

        private void radioButtonClients_CheckedChanged(object sender, EventArgs e)
        {
            dataGridViewSelect.DataSource = FillDataGridView("SELECT * FROM Клиенты");
        }

        private void radioButtonRequirements_CheckedChanged(object sender, EventArgs e)
        {
            dataGridViewSelect.DataSource = FillDataGridView(@"SELECT [ID требования], Район+' - '+CAST (Этаж AS nvarchar(5))+' этаж - '
+CAST (Площадь AS nvarchar(5))+' кв. м.- '+CAST ([Количество комнат] AS nvarchar(5))+' к.' AS Подробнее, Цена AS [Текущая цена],
CAST(Цена*1.2 AS decimal) AS [Повышение цены на 20%],[ID покупателя] 
FROM Требования");

        }

        private void radioButtonSales_CheckedChanged(object sender, EventArgs e)
        {
            dataGridViewSelect.DataSource = FillDataGridView(@"SELECT [ID продажи], Сотрудники.[ID сотрудника], ФИО,
Должность,  [ID помещения], Цена
FROM Продажи, Сотрудники 
WHERE Продажи.[ID сотрудника] =Сотрудники.[ID сотрудника]");
        }

        private void buttonF_select_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxWorker.Text))
            {
                MessageBox.Show("Обязательно укажите ФИО необходимого сотрудника.", "Внимание",
                    MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            if (checkBoxMore.Checked && String.IsNullOrEmpty(textBoxMore.Text))
            {
                MessageBox.Show("Не указана прибыль в условии", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkBoxMore.Checked = false;
                return;
            }
            string sqlSelect = "";
            if (radioButtonDet_Sales.Checked)
            {
                sqlSelect = @"SELECT Сотрудники.[ID сотрудника], ФИО, Район, CAST(Sum(Цена*0.04) AS decimal(16,2)) AS Прибыль
FROM Сотрудники INNER JOIN Продажи ON
Сотрудники.[ID сотрудника]=Продажи.[ID сотрудника]
INNER JOIN Помещения ON
Продажи.[ID помещения]=Помещения.[ID помещения]
AND ФИО LIKE @full_name
GROUP BY Сотрудники.[ID сотрудника], ФИО, Район";
            }
            else
if (radioButtonDet_Type.Checked)
            {
                sqlSelect = @"SELECT Сотрудники.[ID сотрудника], ФИО, Этаж, CAST(Sum(Цена*0.04) AS decimal(16,2)) AS Прибыль
FROM Сотрудники INNER JOIN Продажи ON
Сотрудники.[ID сотрудника]=Продажи.[ID сотрудника]
INNER JOIN Помещения ON
Продажи.[ID помещения]=Помещения.[ID помещения]
AND ФИО LIKE @full_name
GROUP BY Сотрудники.[ID сотрудника], ФИО, Этаж";

            }
            else
            {
                sqlSelect = @"SELECT Персонал.[ID персонала], ФИО, CAST(Sum(Цена*0.04) AS decimal(16,2)) AS Прибыль
FROM Персонал INNER JOIN Продажи ON
Персонал.[ID персонала]=Продажи.[ID персонала]
INNER JOIN Помещения ON
Продажи.[ID помещения]=Помещения.[ID помещения]
AND ФИО LIKE @full_name
GROUP BY Персонал.[ID персонала], ФИО";
            }

            if (checkBoxMore.Checked)
                sqlSelect += " HAVING Sum(Цена*0.04) >@amount";
            if (checkBoxOrder.Checked)
                sqlSelect += " ORDER BY Sum(Цена*0.04) desc";

            SqlConnection connection = new SqlConnection(Properties.Settings.Default.realEststeDaleConnectionString);
            SqlCommand command = connection.CreateCommand();
            command.CommandText = sqlSelect;
            command.Parameters.AddWithValue("@full_name", textBoxWorker.Text +
            "%");

            if (checkBoxMore.Checked)
                try
                {
                    command.Parameters.Add("@amount", SqlDbType.Money).Value =
                    Double.Parse(textBoxMore.Text);
                }
                catch
                {
                    MessageBox.Show("Прибыль в условии должна быть задана числом", "ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    checkBoxMore.Checked = false;
                    return;
                }
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = command;
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridViewFSelect.DataSource = table;
            if (table.Rows.Count == 0) MessageBox.Show("Нет значений!",
            "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonSubquery_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxNumber.Text))
            {
                MessageBox.Show("Обязательно укажите ID необходимого сотрудника",
                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string sqlSelect = "";
            if (radioButtonCorrelated.Checked)
            {
                sqlSelect = @"SELECT Продажи.[ID персонала], Продажи.[ID помещения],
(SELECT (Адрес+ '. Район - ' + Район) FROM Помещения WHERE [ID помещения]=Продажи.[ID помещения]) AS Помещение,
CAST((Цена * 0.04) AS decimal(16, 2)) AS Прибыль,
Продажи.[ID продажи]
FROM Продажи
WHERE [ID персонала] = @number";
            }
            else if (radioButtonNoCorrelated.Checked)
            {
                sqlSelect = @"SELECT * FROM Продажи
WHERE [ID персонала] =@number AND Цена > (SELECT AVG(Цена)
FROM Продажи)";
            }
            else
            {
                MessageBox.Show("Не выбрали вид подзапроса", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SqlConnection connection = new SqlConnection(Properties.Settings.Default.realEststeDaleConnectionString);
            SqlCommand command = connection.CreateCommand();
            command.CommandText = sqlSelect;
            try
            {
                command.Parameters.Add("@number", SqlDbType.Int).Value =
                int.Parse(textBoxNumber.Text);
            }
            catch
            {
                MessageBox.Show("ID сотрудника в условии должен быть задан числом", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = command;
            DataTable table = new DataTable();
            adapter.Fill(table);
            dataGridViewSubquery.DataSource = table;
            if (table.Rows.Count == 0) MessageBox.Show("Нет значений!",
            "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        string fileImage = "";
        private void buttonOpenPhoto_premise_Click(object sender, EventArgs e)
        {
            openFileDialogPremise.Title = "Укажите файл для фото";
            if (openFileDialogPremise.ShowDialog() == DialogResult.OK)
            {
                fileImage = openFileDialogPremise.FileName;
                try
                {
                    PhotoPictureBox_premise.Load(openFileDialogPremise.FileName);
                }
                catch
                {
                    MessageBox.Show("Выбран не тот формат файла", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else fileImage = "";
        }

        void InsertPremise()
        {
            if ((String.IsNullOrEmpty(TextBoxAddress_premise.Text) ||
            (String.IsNullOrEmpty(ListBoxDistrict_premise.Text) || (String.IsNullOrEmpty(TextBoxFloor_premise.Text) ||
            (String.IsNullOrEmpty(TextBoxSquare_premise.Text) || (String.IsNullOrEmpty(TextBoxRooms_premise.Text) ||
            (String.IsNullOrEmpty(TextBoxOwner_premise.Text))))))))
            {
                MessageBox.Show("Обязательно введите адрес, район, этаж, площадь, количество комнат и ID владельца", 
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
            }
            int floor = 0;
            if (!int.TryParse(TextBoxFloor_premise.Text, out floor))
            {
                MessageBox.Show("Некоректное значение этажа!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            double square = 0;
            if (!double.TryParse(TextBoxSquare_premise.Text, out square))
            {
                MessageBox.Show("Некоректное значение площади!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int rooms = 0;
            if (!int.TryParse(TextBoxRooms_premise.Text, out rooms))
            {
                MessageBox.Show("Некоректное значение количества комнат!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idOwner;
            if (!int.TryParse(TextBoxOwner_premise.Text, out idOwner))
            {
                MessageBox.Show("Некоректное значение ID владельца!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sqlInsert = @"INSERT INTO Помещения (Адрес, Район, Этаж,
Площадь, [Количество комнат], [Наличие балкона], Фото,[ID владельца])
VALUES ( @Address, @District, @Floor, @Square, @Rooms,
@Balcony, @Photo, @IdOwner)";
            SqlConnection connection = new SqlConnection(Properties.Settings.Default.realEststeDaleConnectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandText = sqlInsert;
            command.Parameters.Add("@Address", SqlDbType.NVarChar).Value =
            TextBoxAddress_premise.Text;
            command.Parameters.AddWithValue("@District", ListBoxDistrict_premise.Text);
            command.Parameters.AddWithValue("@Floor", floor);
            command.Parameters.AddWithValue("@Square", square);
            command.Parameters.AddWithValue("@Rooms", rooms);
            command.Parameters.AddWithValue("@Balcony", CheckBoxBalcony.Checked);
            if (!String.IsNullOrEmpty(fileImage))
                command.Parameters.AddWithValue("@Photo", File.ReadAllBytes(fileImage));
            else
            {
                command.Parameters.Add("@Photo", SqlDbType.VarBinary);
                command.Parameters["@Photo"].Value = DBNull.Value;
            }
            command.Parameters.AddWithValue("@IdOwner", idOwner);
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception err)
            {
                MessageBox.Show("Ошибка выполнения запроса.\n" + err.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            connection.Close();
            buttonSelectPremises_Click(this, EventArgs.Empty);
        }

        void UpdateDish()
        {
            if (String.IsNullOrEmpty(textBoxId_premise.Text))
            {
                MessageBox.Show("Обязательно укажите ID помещения, для которого будете менять данные", 
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPremise;
            if (!int.TryParse(textBoxId_premise.Text, out idPremise))
            {
                MessageBox.Show("Некоректное значение ID помещения!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int floor = 0;
            if ((!String.IsNullOrEmpty(TextBoxFloor_premise.Text)) && 
                !int.TryParse(TextBoxFloor_premise.Text, out floor))
            {
                MessageBox.Show("Некоректное значение этажа!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            double square = 0;
            if ((!String.IsNullOrEmpty(TextBoxSquare_premise.Text)) && 
                !double.TryParse(TextBoxSquare_premise.Text, out square))
            {
                MessageBox.Show("Некоректное значение площади!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int rooms = 0;
            if ((!String.IsNullOrEmpty(TextBoxRooms_premise.Text)) && 
                !int.TryParse(TextBoxRooms_premise.Text, out rooms))
            {
                MessageBox.Show("Некоректное значение количества комнат!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idOwner;
            if ((!String.IsNullOrEmpty(TextBoxOwner_premise.Text)) && 
                !int.TryParse(TextBoxOwner_premise.Text, out idOwner))
            {
                MessageBox.Show("Некоректное значение ID владельца!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string sqlUpdate = "UPDATE Помещения SET {0} [Наличие балкона]=@Balcony WHERE [ID помещения] = @IdPremise";
            SqlConnection connection = new SqlConnection(Properties.Settings.Default.realEststeDaleConnectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            string sqlValues = "";
            if (!String.IsNullOrEmpty(TextBoxAddress_premise.Text))
                sqlValues += "Адрес=@Address,";
            if (!String.IsNullOrEmpty(ListBoxDistrict_premise.Text))
                sqlValues += "Район=@District,";
            if (!String.IsNullOrEmpty(TextBoxFloor_premise.Text))
                sqlValues += "Этаж=@Floor,";
            if (!String.IsNullOrEmpty(TextBoxSquare_premise.Text))
                sqlValues += "Площадь=@Square,";
            if (!String.IsNullOrEmpty(TextBoxRooms_premise.Text))
                sqlValues += "[Количество комнат]=@Rooms,";
            if (!String.IsNullOrEmpty(fileImage))
                sqlValues += "Фото=@Photo,";
            if (!String.IsNullOrEmpty(TextBoxOwner_premise.Text))
                sqlValues += "[ID владельца]=@IdOwner,";

            command.CommandText = String.Format(sqlUpdate, sqlValues);

            if (!String.IsNullOrEmpty(TextBoxAddress_premise.Text))
                command.Parameters.AddWithValue("@Address", TextBoxAddress_premise.Text);
            if (!String.IsNullOrEmpty(ListBoxDistrict_premise.Text))
                command.Parameters.Add("@District", SqlDbType.NVarChar).Value =
                ListBoxDistrict_premise.Text;
            if (!String.IsNullOrEmpty(TextBoxFloor_premise.Text))
                command.Parameters.AddWithValue("@Floor", floor);
            if (!String.IsNullOrEmpty(TextBoxSquare_premise.Text))
                command.Parameters.AddWithValue("@Square", square);
            if (!String.IsNullOrEmpty(TextBoxRooms_premise.Text))
                command.Parameters.AddWithValue("@Rooms", rooms);
            if (!String.IsNullOrEmpty(fileImage))
                command.Parameters.AddWithValue("@Photo",File.ReadAllBytes(fileImage));
            if (!String.IsNullOrEmpty(TextBoxOwner_premise.Text))
                command.Parameters.AddWithValue("@IdOwner", TextBoxOwner_premise.Text);
            command.Parameters.AddWithValue("@Balcony", CheckBoxBalcony.Checked);
            command.Parameters.AddWithValue("@IdPremise", idPremise);
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception err)
            {
                MessageBox.Show("Ошибка выполнения запроса:\n" + err.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            connection.Close();
            buttonSelectPremises_Click(this, EventArgs.Empty);
        }

        void DeleteDish()
        {
            if (String.IsNullOrEmpty(textBoxId_premise.Text))
            {
                MessageBox.Show("Обязательно укажите ID помещения данные которого необходимо удалить", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idPremise;
            if (!int.TryParse(textBoxId_premise.Text, out idPremise))
            {
                MessageBox.Show("Некоректное значение ID помещения !", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string sqlDelete = @"DELETE FROM Помещения WHERE [ID помещения]=@IdPremise";
            SqlConnection connection = new SqlConnection(Properties.Settings.Default.realEststeDaleConnectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandText = sqlDelete;
            command.Parameters.AddWithValue("@IdPremise", idPremise);
            try
            {
                command.ExecuteNonQuery();
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Ошибка удаления");
            }
            connection.Close();
            buttonSelectPremises_Click(this, EventArgs.Empty);
        }

        private void buttonSelectPremises_Click(object sender, EventArgs e)
        {
            dataGridViewPremise.DataSource = FillDataGridView("SELECT * FROM Помещения");
            DataGridViewImageColumn column =(DataGridViewImageColumn)dataGridViewPremise.Columns["Фото"];
            column.ImageLayout = DataGridViewImageCellLayout.Stretch;
        }

        private void buttonExecuteDML_Click(object sender, EventArgs e)
        {
            if (radioButtonInsert_premise.Checked)
            {
                InsertPremise();
            }
            else if (radioButtonUpdate_premise.Checked)
            {
                UpdateDish();
            }
            else if (radioButtonDelete_premise.Checked)
            {
                DeleteDish();
            }
            else
                MessageBox.Show("Вы не выбрали действие", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void radioButtonDelete_premise_CheckedChanged(object sender, EventArgs e)
        {
            panelPremise.Visible = !radioButtonDelete_premise.Checked;
            textBoxId_premise.ReadOnly = false;
        }

        private void radioButtonInsert_premise_CheckedChanged(object sender, EventArgs e)
        {
            textBoxId_premise.Text = null;
            textBoxId_premise.ReadOnly = true;
        }

        private void radioButtonUpdate_premise_CheckedChanged(object sender, EventArgs e)
        {
            textBoxId_premise.ReadOnly = false;
        }
    }
    

}

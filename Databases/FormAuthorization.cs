using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Databases
{
    public partial class FormAuthorization : Form
    {
        DataBase database = new DataBase();
        public FormAuthorization()
        {
            InitializeComponent();
        }

        private void Loginbutton_Click(object sender, EventArgs e)
        {
            if (NameTextBox.Text != null && PasswordTextBox.Text != null)
            {
                string name = NameTextBox.Text;
                string password = PasswordTextBox.Text;
                string connectionString = @"Data Source=SASHA;Initial Catalog=realEstateSale;User Id = OrlovME; Password = 12391";
                
                try
                {
                    SqlConnection connection = new SqlConnection(connectionString);
                    connection.Open();
                    MessageBox.Show(connection.ConnectionString);
                    this.Hide();
                    //this.Close();
                    FormMain Form = new FormMain();
                    Form.Show();
                    //if(Form.FormClosed==true)
                   // {

                    //}
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }

                
                    
                    //SqlConnection con = new SqlConnection(connectionString);
                    //con.Open();
                    //string sql = "SELECT * FROM Помещения WHERE [ID помещения]=3";
                    //SqlCommand command = con.CreateCommand();
                    //command.CommandText = sql;
                    //SqlCommand command = new SqlCommand(database.getConnection);

               
                //SqlDataAdapter adapter = new SqlDataAdapter();
                //DataTable table= new DataTable();

                //string querystring = $"";
                //SqlCommand command=new SqlCommand(querystring,database.getConnection());
                //adapter.SelectCommand = command;
                //adapter.Fill(table);
            }
        }
    }
}

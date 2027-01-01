using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Week10
{
    public partial class Form1 : Form
    {
        // Chapter 16, slide 19. Change Data Source to match your SQL Server.
        private string conString = "Data Source=(local);Initial Catalog=ContactDB;Integrated Security=SSPI";

        public Form1()
        {
            InitializeComponent();
        }

        // Adapted from Chapter 16, slide 20.
        private void buttonInsert_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textBoxId.Text, out id))
            {
                MessageBox.Show("Enter a whole number for ID.");
                return;
            }

            try
            {
                using (SqlConnection sqlCon = new SqlConnection(conString))
                {
                    string query = "INSERT INTO contact VALUES(@id,@name,@mobile)";
                    using (SqlCommand sqlCmd = new SqlCommand(query, sqlCon))
                    {
                        sqlCmd.Parameters.AddWithValue("@id", id);
                        sqlCmd.Parameters.AddWithValue("@name", textBoxName.Text);
                        sqlCmd.Parameters.AddWithValue("@mobile", textBoxMobile.Text);
                        sqlCon.Open();
                        sqlCmd.ExecuteNonQuery();
                        MessageBox.Show("Saved...");
                    }
                }
                Display();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // Adapted from Chapter 16, slide 21.
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textBoxId.Text, out id))
            {
                MessageBox.Show("Enter a whole number for ID.");
                return;
            }

            try
            {
                using (SqlConnection sqlCon = new SqlConnection(conString))
                {
                    string query = "UPDATE contact SET NAME=@name,MOBILE=@mobile WHERE ID=@id";
                    using (SqlCommand sqlCmd = new SqlCommand(query, sqlCon))
                    {
                        sqlCmd.Parameters.AddWithValue("@id", id);
                        sqlCmd.Parameters.AddWithValue("@name", textBoxName.Text);
                        sqlCmd.Parameters.AddWithValue("@mobile", textBoxMobile.Text);
                        sqlCon.Open();
                        int result = sqlCmd.ExecuteNonQuery();
                        if (result == 0)
                            MessageBox.Show("No contact has that ID.");
                        else
                            MessageBox.Show("Updated...");
                    }
                }
                Display();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // Adapted from Chapter 16, slide 22.
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textBoxId.Text, out id))
            {
                MessageBox.Show("Enter a whole number for ID.");
                return;
            }

            try
            {
                using (SqlConnection sqlCon = new SqlConnection(conString))
                {
                    string query = "DELETE FROM contact WHERE ID=@id";
                    using (SqlCommand sqlCmd = new SqlCommand(query, sqlCon))
                    {
                        sqlCmd.Parameters.AddWithValue("@id", id);
                        sqlCon.Open();
                        int result = sqlCmd.ExecuteNonQuery();
                        if (result == 0)
                            MessageBox.Show("No contact has that ID.");
                        else
                            MessageBox.Show("Deleted...");
                    }
                }
                Display();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // Practice extension: load when asked, so the form opens without a database.
        private void buttonReload_Click(object sender, EventArgs e)
        {
            try
            {
                Display();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // Chapter 16, slide 23: fill a DataSet and show it in the grid.
        private void Display()
        {
            using (SqlConnection sqlCon = new SqlConnection(conString))
            {
                DataSet ds = new DataSet();
                SqlDataAdapter sqlDa = new SqlDataAdapter("SELECT * FROM contact", sqlCon);
                sqlDa.Fill(ds, "contact");
                dataGridViewContact.DataSource = ds.Tables["contact"];
            }
        }
    }
}

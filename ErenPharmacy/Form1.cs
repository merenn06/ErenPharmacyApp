using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ErenPharmacy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string conn = "Server=.;Database=PharmacyDB;Trusted_Connection=True;";

            SqlConnection connection = new SqlConnection(conn);

            string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";

            SqlCommand cmd = new SqlCommand(query, connection);

            // 🔥 PARAMETRELER (EN ÖNEMLİ)
            cmd.Parameters.AddWithValue("@u", txtUsername.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Text);

            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                FormMenu frm = new FormMenu();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı giriş");
            }

            connection.Close();
        }

        // Bunlar boş kalabilir (silmekle uğraşma)
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
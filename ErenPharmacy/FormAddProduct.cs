using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ErenPharmacy
{
    public partial class FormAddProduct : Form
    {
        public FormAddProduct()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // ❗ boş kontrol
            if (txtName.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Boş alan bırakma ❗");
                return;
            }

            // ❗ fiyat kontrol (en önemli fix)
            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Fiyatı doğru gir ❗ (örn: 25 veya 25.5)");
                return;
            }

            string conn = "Server=.;Database=PharmacyDB;Trusted_Connection=True;";

            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query = "INSERT INTO Products (Name, Price) VALUES (@name, @price)";

                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@price", price); // ✅ artık decimal

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Ürün eklendi ✅");

            this.Close();
        }
    }
}
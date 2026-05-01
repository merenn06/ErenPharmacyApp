    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.Windows.Forms;

    namespace ErenPharmacy
    {
        public partial class FormProducts : Form
        {
            public FormProducts()
            {
                InitializeComponent();
            }

            private void LoadData()
            {
                string conn = "Server=.;Database=PharmacyDB;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(conn))
                {
                    string query = "SELECT * FROM Products";

                    SqlDataAdapter da = new SqlDataAdapter(query, connection);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvProducts.DataSource = dt;
                }
            }

            private void FormProducts_Load(object sender, EventArgs e)
            {
                LoadData(); 
            }

            private void btnProducts_Click(object sender, EventArgs e)
            {
                FormAddProduct frm = new FormAddProduct();
                frm.ShowDialog();

                LoadData(); 
            }

            private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
                if (dgvProducts.CurrentRow != null)
                {
                    txtName.Text = dgvProducts.CurrentRow.Cells["Name"].Value.ToString();
                    txtPrice.Text = dgvProducts.CurrentRow.Cells["Price"].Value.ToString();
                }
            }

            private void btnDelete_Click(object sender, EventArgs e)
            {
                if (dgvProducts.CurrentRow == null)
                {
                    MessageBox.Show("Satır seç ❗");
                    return;
                }

                int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Id"].Value);

                string conn = "Server=.;Database=PharmacyDB;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();

                    string query = "DELETE FROM Products WHERE Id = @id";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Silindi ");

                LoadData(); // grid yenile  
            }

            private void btnUpdate_Click(object sender, EventArgs e)
            {
                if (dgvProducts.CurrentRow == null)
                {
                    MessageBox.Show("Satır seç ❗");
                    return;
                }

                int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Id"].Value);

                decimal price;
                if (!decimal.TryParse(txtPrice.Text, out price))
                {
                    MessageBox.Show("Fiyat hatalı ❗");
                    return;
                }

                string conn = "Server=.;Database=PharmacyDB;Trusted_Connection=True;";

                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();

                    string query = "UPDATE Products SET Name=@name, Price=@price WHERE Id=@id";

                    SqlCommand cmd = new SqlCommand(query, connection);

                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Güncellendi ✏️");

                LoadData();
            }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string conn = "Server=.;Database=PharmacyDB;Trusted_Connection=True;";

            using (SqlConnection connection = new SqlConnection(conn))
            {
                string query = "SELECT * FROM Products WHERE Name LIKE @search";

                SqlDataAdapter da = new SqlDataAdapter(query, connection);
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProducts.DataSource = dt;
            }
        }
    }
    }
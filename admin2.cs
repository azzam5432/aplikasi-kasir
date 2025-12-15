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

namespace tugas_kp_1
{
    public partial class admin2 : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True");
        DataTable dt;
        private int user;

        private int selectedUserId = -1;
        public admin2(int userId)
        {
            InitializeComponent();
            user = userId;
            LoadData();
            cbkategori.Items.AddRange(new string[] { "Admin", "Kasir", "Gudang" });
        }
        private void LoadData(string filter = "")
        {
            using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
            {
                conn.Open();
                string query = "SELECT * FROM tbl_user";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void admin2_Load(object sender, EventArgs e)
        {
            LoadData();
            panel2.Visible = false;
            panel3.Visible = false;
        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();
                    string query = "INSERT INTO tbl_user (no_induk, username, password, role, alamat, no_telp) VALUES (@no_induk, @username, @password, @role, @alamat, @no_telp)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@no_induk", txtni.Text);
                        cmd.Parameters.AddWithValue("@username", txtnama.Text);
                        cmd.Parameters.AddWithValue("@password", txtpass.Text);
                        cmd.Parameters.AddWithValue("@role", cbkategori.Text);
                        cmd.Parameters.AddWithValue("@alamat", txtalamat.Text);
                        cmd.Parameters.AddWithValue("@no_telp", txttelp.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User berhasil ditambahkan.");
                LoadData();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambahkan user: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtni.Text = dataGridView1.Rows[e.RowIndex].Cells["no_induk"].Value.ToString();
                txtnama.Text = dataGridView1.Rows[e.RowIndex].Cells["username"].Value.ToString();
                txtpass.Text = dataGridView1.Rows[e.RowIndex].Cells["password"].Value.ToString();
                cbkategori.Text = dataGridView1.Rows[e.RowIndex].Cells["role"].Value.ToString();
                txtalamat.Text = dataGridView1.Rows[e.RowIndex].Cells["alamat"].Value.ToString();
                txttelp.Text = dataGridView1.Rows[e.RowIndex].Cells["no_telp"].Value.ToString();
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data yang ingin diedit!");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            selectedUserId = Convert.ToInt32(row.Cells["user_id"].Value);

            // Pindahkan ke TextBox
            txtni.Text = row.Cells["no_induk"].Value.ToString();
            txtnama.Text = row.Cells["username"].Value.ToString();
            txtpass.Text = row.Cells["password"].Value.ToString();
            cbkategori.Text = row.Cells["role"].Value.ToString();
            txtalamat.Text = row.Cells["alamat"].Value.ToString();
            txttelp.Text = row.Cells["no_telp"].Value.ToString();

            panel3.Visible = true;
        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data yang ingin dihapus!");
                return;
            }

            int userID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["user_id"].Value);

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM tbl_user WHERE user_id=@user_id", conn);
                cmd.Parameters.AddWithValue("@user_id", userID);
                cmd.ExecuteNonQuery();
                conn.Close();
                LoadData();
                MessageBox.Show("User berhasil dihapus!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus user: " + ex.Message);
            }
        }
        private void ResetForm()
        {
            txtni.Clear();
            txtnama.Clear();
            txtpass.Clear();
            cbkategori.SelectedIndex = -1;
            txtalamat.Clear();
            txttelp.Clear();
            selectedUserId = -1;
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();
                    string query = "SELECT * FROM tbl_user " +
                           "WHERE no_induk LIKE @keyword " +
                           "OR username LIKE @keyword " +
                           "OR password LIKE @keyword " +
                           "OR role LIKE @keyword " +
                           "OR alamat LIKE @keyword " +
                           "OR no_telp LIKE @keyword";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + txtsearch.Text + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnsimpan_Click(object sender, EventArgs e)
        {
            if (selectedUserId == -1)
            {
                MessageBox.Show("Tidak ada data yang dipilih untuk diubah!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE tbl_user SET no_induk=@no_induk, username=@username, password=@password, role=@role, alamat=@alamat, no_telp=@no_telp WHERE user_id=@user_id",
                        conn);

                    cmd.Parameters.AddWithValue("@no_induk", txtni.Text);
                    cmd.Parameters.AddWithValue("@username", txtnama.Text);
                    cmd.Parameters.AddWithValue("@password", txtpass.Text);
                    cmd.Parameters.AddWithValue("@role", cbkategori.Text);
                    cmd.Parameters.AddWithValue("@alamat", txtalamat.Text);
                    cmd.Parameters.AddWithValue("@no_telp", txttelp.Text);
                    cmd.Parameters.AddWithValue("@user_id", selectedUserId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("User berhasil diubah!");
                panel3.Visible = false;
                LoadData();
                ResetForm();
                selectedUserId = -1; // reset setelah simpan
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah user: " + ex.Message);
            }
        }

        private void btnfilter_Click(object sender, EventArgs e)
        {
            if (dt == null) return; // pastikan data sudah diload

            DataView dv = new DataView(dt);
            dv.RowFilter = string.Format(
                "no_induk LIKE '%{0}%' OR username LIKE '%{0}%' OR password LIKE '%{0}%' OR role LIKE '%{0}%' OR alamat LIKE '%{0}%' OR no_telp LIKE '%{0}%'",
                txtsearch.Text.Replace("'", "''") // escape tanda kutip
            );
            dataGridView1.DataSource = dv;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnama.Text) &&
                string.IsNullOrWhiteSpace(txtni.Text) &&
                string.IsNullOrWhiteSpace(txtpass.Text) &&
                string.IsNullOrWhiteSpace(txtalamat.Text) &&
                string.IsNullOrWhiteSpace(txttelp.Text) &&
                string.IsNullOrWhiteSpace(cbkategori.Text))
            {
                // semua kosong → panel bisa hide
                panel2.Visible = false;
                panel3.Visible = false;
            }
            else
            {
                // kalau ada isi, kasih peringatan
                MessageBox.Show("Kosongkan semua data dulu sebelum menutup panel.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        

        private void btnlog_Click(object sender, EventArgs e)
        {
            Form admin1 = new admin1(user);
            admin1.Show();
            this.Hide();
        }

        private void btnku_Click(object sender, EventArgs e)
        {
            Form admin2 = new admin2(user);
            admin2.Show();
            this.Hide();
        }

        private void btndash_Click(object sender, EventArgs e)
        {
            Form admin3 = new admin3(user);
            admin3.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();

                    // Simpan log logout
                    string logQuery = "INSERT INTO tbl_log (user_id, aktivitas, waktu) VALUES (@user_id, @aktivitas, @waktu)";
                    SqlCommand cmd = new SqlCommand(logQuery, conn);
                    cmd.Parameters.AddWithValue("@user_id", user);
                    cmd.Parameters.AddWithValue("@aktivitas", "Logout");
                    cmd.Parameters.AddWithValue("@waktu", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }

                // Kembali ke form login
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Logout: " + ex.Message);
            }
        }
    }
}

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
    public partial class gudang2 : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True");
        private int userId;
        int selectedStokId = -1;
        public gudang2(int uid)
        {
            InitializeComponent();
            userId = uid;
            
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
                    cmd.Parameters.AddWithValue("@user_id", userId);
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

        private void btnkb_Click(object sender, EventArgs e)
        {
            Form gudang1 = new gudang1(userId);
            gudang1.Show();
            this.Hide();
        }
        private void LoadDataStok()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();
                    string query = @"SELECT s.stok_id, 
                                    p.produk_id,      
                                    p.kode_barang, 
                                    p.nama_barang,   
                                    p.jenis_barang,   
                                    s.jumlah_input, 
                                    s.jumlah_stok, 
                                    s.tanggal_input, 
                                    s.tgl_kadaluarsa
                             FROM tbl_stok s
                             INNER JOIN tbl_produk p ON s.produk_id = p.produk_id";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                    // Optional: ubah header biar rapih
                    dataGridView1.Columns["stok_id"].HeaderText = "ID Stok";
                    dataGridView1.Columns["produk_id"].HeaderText = "ID Produk";
                    dataGridView1.Columns["kode_barang"].HeaderText = "Kode Barang";
                    dataGridView1.Columns["nama_barang"].HeaderText = "Nama Barang";
                    dataGridView1.Columns["jenis_barang"].HeaderText = "Jenis Barang";
                    dataGridView1.Columns["jumlah_input"].HeaderText = "Jumlah Input";
                    dataGridView1.Columns["jumlah_stok"].HeaderText = "Jumlah Stok";
                    dataGridView1.Columns["tanggal_input"].HeaderText = "Tanggal Input";
                    dataGridView1.Columns["tgl_kadaluarsa"].HeaderText = "Kadaluarsa";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load data stok: " + ex.Message);
            }
        }

        private void gudang2_Load(object sender, EventArgs e)
        {
            LoadDataStok();
            panel2.Visible = false;
            LoadProduk();
        }
        

        private void btntambah_Click(object sender, EventArgs e)
        {
            if (cbbarang.SelectedValue == null || string.IsNullOrWhiteSpace(txtjumlah.Text))
            {
                MessageBox.Show("Pilih produk dan masukkan jumlah stok!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();
                    string query = "INSERT INTO tbl_stok (produk_id, jumlah_input, jumlah_stok, tanggal_input, tgl_kadaluarsa) " +
                                   "VALUES (@produk_id, @jumlah_input, @jumlah_stok, @tanggal_input, @tanggal_kadaluarsa)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@produk_id", cbbarang.SelectedValue);
                    cmd.Parameters.AddWithValue("@jumlah_input", Convert.ToInt32(txtjumlah.Text));
                    cmd.Parameters.AddWithValue("@jumlah_stok", Convert.ToInt32(txtjumlah.Text)); // stok awal = jumlah input
                    cmd.Parameters.AddWithValue("@tanggal_input", DateTime.Now);
                    cmd.Parameters.AddWithValue("@tanggal_kadaluarsa", dateTimePicker1.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Stok baru berhasil ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDataStok();  // refresh DataGridView
                ResetForm(); // kosongkan form
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah stok: " + ex.Message);
            }
        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data stok yang ingin dihapus!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int stokId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["stok_id"].Value);

            DialogResult confirm = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus stok ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                    {
                        conn.Open();

                        // query aman: hanya hapus dari tbl_stok
                        string query = "DELETE FROM tbl_stok WHERE stok_id = @id";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", stokId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                                MessageBox.Show("Data stok berhasil dihapus!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            else
                                MessageBox.Show("Data stok tidak ditemukan!", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    LoadDataStok(); // refresh DataGridView
                    ResetForm();    // kosongkan form
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus stok: " + ex.Message);
                }
            }
        }

        private void ResetForm()
        {
            cbbarang.SelectedIndex = -1;
            txtkode.Clear();
            txtnama.Clear();
            txtjenis.Clear();
            txtjumlah.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data stok yang ingin diedit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            // simpan stok_id ke variabel global
            selectedStokId = Convert.ToInt32(row.Cells["stok_id"].Value);

            cbbarang.SelectedValue = row.Cells["produk_id"].Value;
            txtjumlah.Text = row.Cells["jumlah_stok"].Value.ToString();
            dateTimePicker1.Value = Convert.ToDateTime(row.Cells["tgl_kadaluarsa"].Value);

            // field yang berasal dari produk (tidak boleh diedit di stok)
            txtkode.Text = row.Cells["kode_barang"].Value.ToString();
            txtnama.Text = row.Cells["nama_barang"].Value.ToString();
            txtjenis.Text = row.Cells["jenis_barang"].Value.ToString();

            // disable supaya tidak bisa diubah
            txtkode.Enabled = false;
            txtnama.Enabled = false;
            txtjenis.Enabled = false;
        }

        private void btnsimpan_Click(object sender, EventArgs e)
        {
            if (selectedStokId == -1)
            {
                MessageBox.Show("Pilih data stok yang ingin disimpan perubahannya!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();
                    string query = "UPDATE tbl_stok SET jumlah_stok=@jumlah, tgl_kadaluarsa=@kadaluarsa " +
                                   "WHERE stok_id=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@jumlah", Convert.ToInt32(txtjumlah.Text));
                    cmd.Parameters.AddWithValue("@kadaluarsa", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@id", selectedStokId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data stok berhasil diperbarui!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDataStok();   // refresh datagrid
                ResetForm();  // kosongkan form
                selectedStokId = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan perubahan: " + ex.Message);
            }
        }

        private void cbbarang_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbbarang.SelectedItem is DataRowView drv)
            {
                txtkode.Text = drv["kode_barang"].ToString();
                txtnama.Text = drv["nama_barang"].ToString();
                txtjenis.Text = drv["jenis_barang"].ToString();
            }
            else
            {
                txtkode.Clear();
                txtnama.Clear();
                txtjenis.Clear();
            }
        }
        private void LoadProduk()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();

                    // Ambil semua produk, urutkan biar rapi
                    string sql = "SELECT produk_id, kode_barang, nama_barang, jenis_barang FROM tbl_produk ORDER BY nama_barang";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bersihkan dulu
                    cbbarang.DataSource = null;
                    cbbarang.Items.Clear();

                    // Binding ulang
                    cbbarang.DisplayMember = "nama_barang";  // yang ditampilkan di combobox
                    cbbarang.ValueMember = "produk_id";      // yang tersimpan di SelectedValue
                    cbbarang.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load produk: " + ex.Message);
            }
        }
    }
}

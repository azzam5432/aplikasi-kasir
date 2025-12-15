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
    public partial class gudang1 : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True");
        private int userId;

        public gudang1(int uid)
        {
            InitializeComponent();
            userId = uid;
        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();

                    string query = "SELECT p.produk_id, p.kode_barang, p.nama_barang, p.jenis_barang, p.satuan, " +
                                   "p.harga_satuan, s.jumlah_stok, s.tgl_kadaluarsa, s.tanggal_input " +
                                   "FROM tbl_produk p " +
                                   "JOIN tbl_stok s ON p.produk_id = s.produk_id";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data: " + ex.Message);
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();

                    // 1. Insert ke tbl_produk
                    string queryProduk = "INSERT INTO tbl_produk (kode_barang, nama_barang, jenis_barang, satuan, harga_satuan) " +
                                         "OUTPUT INSERTED.produk_id " +
                                         "VALUES (@kode, @nama, @jenis, @satuan, @harga)";
                    SqlCommand cmdProduk = new SqlCommand(queryProduk, conn);
                    cmdProduk.Parameters.AddWithValue("@kode", txtkode.Text);
                    cmdProduk.Parameters.AddWithValue("@nama", txtnama.Text);
                    cmdProduk.Parameters.AddWithValue("@jenis", cbjenis.Text);
                    cmdProduk.Parameters.AddWithValue("@satuan", cbsatuan.Text);
                    cmdProduk.Parameters.AddWithValue("@harga", Convert.ToDecimal(txtharga.Text));

                    int produkId = (int)cmdProduk.ExecuteScalar();

                    // 2. Insert stok awal ke tbl_stok
                    string queryStok = "INSERT INTO tbl_stok (produk_id, jumlah_input, jumlah_stok, tanggal_input, tgl_kadaluarsa) " +
                                       "VALUES (@produkId, @jumlah, @jumlah, @tanggalInput, @kadaluarsa)";
                    SqlCommand cmdStok = new SqlCommand(queryStok, conn);
                    cmdStok.Parameters.AddWithValue("@produkId", produkId);
                    cmdStok.Parameters.AddWithValue("@jumlah", Convert.ToInt32(txtjumlah.Text));
                    cmdStok.Parameters.AddWithValue("@tanggalInput", DateTime.Now);
                    cmdStok.Parameters.AddWithValue("@kadaluarsa", dateTimePicker1.Value);

                    cmdStok.ExecuteNonQuery();

                    MessageBox.Show("Produk baru berhasil ditambahkan beserta stok awal!");
                    LoadData();
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambahkan produk: " + ex.Message);
            }
        }

        private void gudang1_Load(object sender, EventArgs e)
        {
            LoadData();
            panel2.Visible = false;
        }
        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtkode.Text = row.Cells["kode_barang"].Value.ToString();
                txtnama.Text = row.Cells["nama_barang"].Value.ToString();
                cbjenis.Text = row.Cells["jenis_barang"].Value.ToString();
                cbsatuan.Text = row.Cells["satuan"].Value.ToString();
                txtjumlah.Text = row.Cells["jumlah_stok"].Value.ToString();
                txtharga.Text = row.Cells["harga_satuan"].Value.ToString();

                if (row.Cells["tgl_kadaluarsa"].Value != DBNull.Value)
                {
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["tgl_kadaluarsa"].Value);
                }
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                txtkode.Text = row.Cells["kode_barang"].Value.ToString();
                txtnama.Text = row.Cells["nama_barang"].Value.ToString();
                cbjenis.Text = row.Cells["jenis_barang"].Value.ToString();
                cbsatuan.Text = row.Cells["satuan"].Value.ToString();
                txtjumlah.Text = row.Cells["jumlah_stok"].Value.ToString();
                txtharga.Text = row.Cells["harga_satuan"].Value.ToString();

                if (row.Cells["tgl_kadaluarsa"].Value != DBNull.Value)
                {
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["tgl_kadaluarsa"].Value);
                }

                // Disable kolom yang tidak boleh diubah
                txtkode.Enabled = false;
                cbjenis.Enabled = false;
                txtjumlah.Enabled = false;
                dateTimePicker1.Enabled = false;
                panel2.Visible = true;

                MessageBox.Show("Silakan ubah data Nama Barang, Satuan, atau Harga, lalu klik Simpan.");

            }
            else
            {
                MessageBox.Show("Pilih baris data yang ingin diedit terlebih dahulu.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Pilih data yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ambil produk_id dari baris yang dipilih
                int produkId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["produk_id"].Value);

                // Validasi input
                if (string.IsNullOrWhiteSpace(txtnama.Text) ||
                    string.IsNullOrWhiteSpace(cbsatuan.Text) ||
                    string.IsNullOrWhiteSpace(txtharga.Text))
                {
                    MessageBox.Show("Nama barang, Satuan, dan Harga harus diisi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtharga.Text, out decimal harga))
                {
                    MessageBox.Show("Harga harus berupa angka!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();
                    string query = @"UPDATE tbl_produk 
                             SET nama_barang=@nama_barang, 
                                 satuan=@satuan, 
                                 harga_satuan=@harga_satuan
                             WHERE produk_id=@produk_id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nama_barang", txtnama.Text);
                    cmd.Parameters.AddWithValue("@satuan", cbsatuan.Text);
                    cmd.Parameters.AddWithValue("@harga_satuan", harga);
                    cmd.Parameters.AddWithValue("@produk_id", produkId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Data barang berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                panel2.Visible = false;
                LoadData();   // refresh DataGridView
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ResetForm()
        {
            txtkode.Clear();
            txtnama.Clear();
            cbjenis.SelectedIndex = -1;
            cbsatuan.SelectedIndex = -1;
            txtjumlah.Clear();
            txtharga.Clear();
            dateTimePicker1.Value = DateTime.Now; // reset ke tanggal hari ini

            // Aktifkan semua field kembali (kalau sebelumnya di-disable saat edit)
            txtkode.Enabled = true;
            cbjenis.Enabled = true;
            txtjumlah.Enabled = true;
            dateTimePicker1.Enabled = true;

            // fokus ke textbox pertama
            txtkode.Focus();
        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data yang ingin dihapus!", "Hapus Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ambil produk_id dari baris yang dipilih
            int produkId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["produk_id"].Value);

            var result = MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?",
                                         "Konfirmasi Hapus",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                    {
                        conn.Open();

                        // Hapus stok terkait produk (FK)
                        string deleteStok = "DELETE FROM tbl_stok WHERE produk_id=@produk_id";
                        using (SqlCommand cmdStok = new SqlCommand(deleteStok, conn))
                        {
                            cmdStok.Parameters.AddWithValue("@produk_id", produkId);
                            cmdStok.ExecuteNonQuery();
                        }

                        // Hapus produk
                        string deleteProduk = "DELETE FROM tbl_produk WHERE produk_id=@produk_id";
                        using (SqlCommand cmdProduk = new SqlCommand(deleteProduk, conn))
                        {
                            cmdProduk.Parameters.AddWithValue("@produk_id", produkId);
                            cmdProduk.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Data berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData(); // refresh DataGridView
                    ResetForm(); // kosongkan textbox
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void btnks_Click(object sender, EventArgs e)
        {
            Form gudang2 = new gudang2(userId);
            gudang2.Show();
            this.Hide();
        }

        private void txtcb_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();

                    string query = @"SELECT p.produk_id, p.kode_barang, p.nama_barang, 
                                    p.jenis_barang, p.satuan, p.harga_satuan, 
                                    s.jumlah_stok, s.tgl_kadaluarsa
                             FROM tbl_produk p
                             LEFT JOIN tbl_stok s ON p.produk_id = s.produk_id
                             WHERE p.kode_barang LIKE @keyword
                                OR p.nama_barang LIKE @keyword
                                OR p.jenis_barang LIKE @keyword
                                OR p.satuan LIKE @keyword
                                OR CAST(p.harga_satuan AS VARCHAR) LIKE @keyword
                                OR CAST(s.jumlah_stok AS VARCHAR) LIKE @keyword
                                OR CONVERT(VARCHAR, s.tgl_kadaluarsa, 23) LIKE @keyword";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + txtcb.Text + "%");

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
    }
}

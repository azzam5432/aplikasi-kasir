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
    public partial class kasir1 : Form
    {
        private int userId;
        SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True");
        public kasir1(int uid)
        {
            InitializeComponent();
            userId = uid;
        }

        private void kasir1_Load(object sender, EventArgs e)
        {
            LoadBarang();
            LoadNamaPembeli();
            LoadSemuaTransaksi();

            // 🔹 Kosongkan harga saat awal
            txths.Clear();

            // 🔹 Event ketika barang dipilih
            cbnb.SelectedIndexChanged += (s, ev) =>
            {
                if (cbnb.SelectedValue != null)
                {
                    DataRowView drv = cbnb.SelectedItem as DataRowView;
                    if (drv != null)
                    {
                        txths.Text = drv["harga_satuan"].ToString();
                    }
                }
            };

            cbnp.SelectedIndexChanged += cbnp_SelectedIndexChanged;
        }

        private void LoadBarang()
        {
            try
            {
                conn.Open();
                string query = "SELECT produk_id, nama_barang, harga_satuan FROM tbl_produk";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                conn.Close();

                cbnb.DataSource = dt;
                cbnb.DisplayMember = "nama_barang";
                cbnb.ValueMember = "produk_id";
                cbnb.SelectedIndex = -1; // ✅ Tidak langsung memilih barang
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data barang: " + ex.Message);
                conn.Close();
            }
        }
        private void LoadNamaPembeli()
        {
            try
            {
                conn.Open();

                string query = @"SELECT DISTINCT nama_pembeli 
                         FROM tbl_transaksi 
                         WHERE sudah_bayar = 0";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader dr = cmd.ExecuteReader();

                cbnp.Items.Clear();
                while (dr.Read())
                {
                    cbnp.Items.Add(dr["nama_pembeli"].ToString());
                }

                dr.Close();
                conn.Close();   // ← PERBAIKAN
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data pembeli: " + ex.Message);
                conn.Close();
            }

        }

        private void btnmasukkan_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtnp.Text))
                {
                    MessageBox.Show("Masukkan nama pembeli terlebih dahulu!");
                    return;
                }

                if (cbnb.SelectedValue == null)
                {
                    MessageBox.Show("Pilih nama barang terlebih dahulu!");
                    return;
                }

                string namaPembeli = txtnp.Text.Trim();
                string namaBarang = cbnb.Text.Trim();
                decimal hargaSatuan = decimal.Parse(txths.Text);
                int jumlah = int.Parse(txtquantitas.Text);
                decimal subtotal = hargaSatuan * jumlah;

                conn.Open();

                // 🔍 Cek stok barang
                string cekStok = "SELECT jumlah_stok FROM tbl_stok WHERE produk_id = @pid";
                SqlCommand cmdCekStok = new SqlCommand(cekStok, conn);
                cmdCekStok.Parameters.AddWithValue("@pid", cbnb.SelectedValue);
                object stokObj = cmdCekStok.ExecuteScalar();

                if (stokObj == null)
                {
                    MessageBox.Show("Data stok untuk barang ini belum ada!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    conn.Close();
                    return;
                }

                int stokTersedia = Convert.ToInt32(stokObj);
                if (stokTersedia < jumlah)
                {
                    MessageBox.Show($"Stok tidak mencukupi! Stok tersisa: {stokTersedia}", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    conn.Close();
                    return;
                }

                // 🔍 Cek apakah nama pembeli sudah ada
                string cekNama = "SELECT COUNT(*) FROM tbl_transaksi WHERE nama_pembeli = @nama";
                SqlCommand cmdCek = new SqlCommand(cekNama, conn);
                cmdCek.Parameters.AddWithValue("@nama", namaPembeli);
                int ada = (int)cmdCek.ExecuteScalar();

                if (ada > 0)
                {
                    DialogResult konfirmasi = MessageBox.Show(
                        "Anda sudah memiliki data dengan nama ini.\nApakah Anda yakin ingin menambahkan pembeli ini?",
                        "Konfirmasi",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (konfirmasi == DialogResult.No)
                    {
                        conn.Close();
                        ResetInput();
                        return;
                    }
                }

                // ✅ Buat transaksi baru (sekarang sudah ada kolom total_bayar)
                string insertTransaksi = @"
            INSERT INTO tbl_transaksi (tanggal, nama_pembeli, uang_bayar, kembalian, total_bayar)
            VALUES (@tanggal, @nama, 0, 0, 0);
            SELECT SCOPE_IDENTITY();";

                SqlCommand cmdInsertTransaksi = new SqlCommand(insertTransaksi, conn);
                cmdInsertTransaksi.Parameters.AddWithValue("@tanggal", DateTime.Now);
                cmdInsertTransaksi.Parameters.AddWithValue("@nama", namaPembeli);
                int transaksiId = Convert.ToInt32(cmdInsertTransaksi.ExecuteScalar());

                // ✅ Masukkan detail transaksi
                string insertDetail = @"
            INSERT INTO tbl_detail_transaksi (transaksi_id, produk_id, nama_barang, harga_satuan, jumlah, subtotal)
            VALUES (@tid, @pid, @barang, @harga, @jumlah, @subtotal)";
                SqlCommand cmdInsertDetail = new SqlCommand(insertDetail, conn);
                cmdInsertDetail.Parameters.AddWithValue("@tid", transaksiId);
                cmdInsertDetail.Parameters.AddWithValue("@pid", cbnb.SelectedValue);
                cmdInsertDetail.Parameters.AddWithValue("@barang", namaBarang);
                cmdInsertDetail.Parameters.AddWithValue("@harga", hargaSatuan);
                cmdInsertDetail.Parameters.AddWithValue("@jumlah", jumlah);
                cmdInsertDetail.Parameters.AddWithValue("@subtotal", subtotal);
                cmdInsertDetail.ExecuteNonQuery();

                // 🔻 Kurangi stok
                string updateStok = @"
            UPDATE tbl_stok
            SET jumlah_stok = jumlah_stok - @jumlah
            WHERE produk_id = @pid";
                SqlCommand cmdUpdateStok = new SqlCommand(updateStok, conn);
                cmdUpdateStok.Parameters.AddWithValue("@jumlah", jumlah);
                cmdUpdateStok.Parameters.AddWithValue("@pid", cbnb.SelectedValue);
                cmdUpdateStok.ExecuteNonQuery();

                // 🔁 Update total bayar di transaksi
                string updateTotal = @"
            UPDATE tbl_transaksi
            SET total_bayar = (
                SELECT SUM(subtotal)
                FROM tbl_detail_transaksi
                WHERE transaksi_id = @tid
            )
            WHERE transaksi_id = @tid";
                SqlCommand cmdUpdate = new SqlCommand(updateTotal, conn);
                cmdUpdate.Parameters.AddWithValue("@tid", transaksiId);
                cmdUpdate.ExecuteNonQuery();

                MessageBox.Show("Data berhasil dimasukkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                conn.Close();

                // 🔄 Refresh tampilan
                LoadNamaPembeli();
                LoadSemuaTransaksi();
                ResetInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        private void cbnp_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbnp.SelectedItem == null)
                return;

            string namaPembeli = cbnp.SelectedItem.ToString();

            try
            {
                conn.Open();

                // 🔹 Ambil total harga (subtotal) dari tabel tbl_detail_transaksi
                //    berdasarkan nama pembeli dari tbl_transaksi
                string query = @"
            SELECT SUM(d.subtotal)
            FROM tbl_detail_transaksi d
            INNER JOIN tbl_transaksi t ON d.transaksi_id = t.transaksi_id
            WHERE t.nama_pembeli = @nama_pembeli";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama_pembeli", namaPembeli);

                object result = cmd.ExecuteScalar();
                conn.Close();

                decimal totalHarga = 0;
                if (result != DBNull.Value)
                    totalHarga = Convert.ToDecimal(result);

                lblth.Text = "Rp. " + totalHarga.ToString("N0"); // Format ribuan, contoh: Rp. 15.000
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghitung total harga: " + ex.Message);
                conn.Close();
            }
        }

        private void ResetInput()
        {
            txtnp.Clear();
            txtquantitas.Clear();
            cbnb.SelectedIndex = -1;
            txths.Clear();
            cbnb.Visible = true;
            txths.Visible = true;
        }
        private void LoadKeranjang(SqlConnection conn)
        {
            string query = "SELECT detail_id, produk_id, nama_barang, harga_satuan, jumlah, subtotal FROM tbl_detail_transaksi WHERE transaksi_id IS NULL";
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                // Hitung total harga
                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                {
                    total += Convert.ToDecimal(row["subtotal"]);
                }
                lblth.Text = total.ToString("N2");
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

        private void btnbayar_Click(object sender, EventArgs e)
        {
            if (cbnp.SelectedItem == null)
            {
                MessageBox.Show("Pilih nama pembeli dahulu!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtub.Text))
            {
                MessageBox.Show("Masukkan uang bayar!");
                return;
            }

            try
            {
                string namaPembeli = cbnp.Text;

                decimal totalHarga = decimal.Parse(lblth.Text.Replace("Rp.", "").Trim());
                decimal uangBayar = decimal.Parse(txtub.Text);

                if (uangBayar < totalHarga)
                {
                    MessageBox.Show("Uang tidak cukup!");
                    return;
                }

                decimal kembalian = uangBayar - totalHarga;
                lblkembalian.Text = "Rp. " + kembalian.ToString("N0");

                conn.Open();

                string update = @"
            UPDATE tbl_transaksi
            SET uang_bayar = @bayar,
                kembalian = @kembalian,
                sudah_bayar = 1
            WHERE nama_pembeli = @nama";

                SqlCommand cmd = new SqlCommand(update, conn);
                cmd.Parameters.AddWithValue("@bayar", uangBayar);
                cmd.Parameters.AddWithValue("@kembalian", kembalian);
                cmd.Parameters.AddWithValue("@nama", namaPembeli);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Pembayaran berhasil!");

                // REFRESH SAJA—TIDAK BOLEH HAPUS ROW MANUAL
                LoadNamaPembeli();
                LoadSemuaTransaksi();

                // Reset input
                txtub.Clear();
                lblkembalian.Text = "Rp. 0";
                lblth.Text = "Rp. 0";
                cbnp.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat membayar: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void LoadSemuaTransaksi()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True"))
                {
                    conn.Open();
                    string query = @"
            SELECT 
                t.nama_pembeli,
                d.nama_barang,
                d.harga_satuan,
                d.jumlah,
                d.subtotal
            FROM tbl_detail_transaksi d
            INNER JOIN tbl_transaksi t 
                ON d.transaksi_id = t.transaksi_id
            WHERE t.sudah_bayar = 0
            ORDER BY t.tanggal DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error LoadSemuaTransaksi: " + ex.Message);
            }
        }

        private void LoadTransaksi()
        {
            using (SqlConnection conn = new SqlConnection("YOUR CONNECTION STRING"))
            {
                conn.Open();

                string query = "SELECT * FROM tbl_transaksi";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                conn.Close();
            }
        }
    }
}

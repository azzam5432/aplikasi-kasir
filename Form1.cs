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
using static System.Collections.Specialized.BitVector32;

namespace tugas_kp_1
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=lenovo\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtpass.UseSystemPasswordChar = true;
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtuser.Text == "" || txtpass.Text == "")
                {
                    MessageBox.Show("Harap isi Username dan Password", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn.Open();
                string query = "SELECT user_id, username, role FROM tbl_user WHERE username=@username AND password=@password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", txtuser.Text);
                cmd.Parameters.AddWithValue("@password", txtpass.Text);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    int uid = Convert.ToInt32(reader["user_id"]);
                    string kategori = reader["role"].ToString();

                    // ✅ Tutup reader dulu supaya connection bebas dipakai
                    reader.Close();

                    // Simpan log login
                    string logQuery = "INSERT INTO tbl_log (user_id, aktivitas, waktu) VALUES (@user_id, @aktivitas, @waktu)";
                    SqlCommand logCmd = new SqlCommand(logQuery, conn);
                    logCmd.Parameters.AddWithValue("@user_id", uid);
                    logCmd.Parameters.AddWithValue("@aktivitas", "Login");
                    logCmd.Parameters.AddWithValue("@waktu", DateTime.Now);
                    logCmd.ExecuteNonQuery();

                    // ✅ Panggil form sesuai role
                    if (kategori == "Admin") 
                    {
                        admin1 formAdmin = new admin1(uid);
                        formAdmin.Show();
                    }
                    else if (kategori == "Gudang")
                    {
                        gudang1 formGudang = new gudang1(uid);
                        formGudang.Show();
                    }
                    else if (kategori == "Kasir")
                    {
                        kasir1 formKasir = new kasir1(uid);
                        formKasir.Show();
                    }

                    this.Hide();
                }
                else
                {
                    conn.Close();
                    MessageBox.Show("Username atau Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Terjadi Kesalahan: " + ex.Message);
            }
        }
        

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtpass.UseSystemPasswordChar = false;
            }
            else
            {
                txtpass.UseSystemPasswordChar = true;
            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtuser.Text = string.Empty;
            txtpass.Text = string.Empty;
            txtuser.Focus();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}

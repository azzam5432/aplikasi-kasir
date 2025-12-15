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
    public partial class admin1 : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True");
        private int user; // Ini akan dipakai untuk log aktivitas

        public admin1(int userId)
        {
            InitializeComponent();
            user = userId;
        }

        public admin1()
        {
            InitializeComponent();
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void admin1_Load(object sender, EventArgs e)
        {
            TampilkanLogAktivitas();
        }
        private void TampilkanLogAktivitas()
        {
            try
            {
                conn.Open();
                string query = @"
                SELECT 
                    L.log_id AS [log_id], 
                    U.username, 
                    U.role, 
                    L.aktivitas AS [aktivitas], 
                    L.waktu AS [waktu] 
                FROM tbl_log L 
                JOIN tbl_user U ON L.user_id = U.user_id 
                ORDER BY L.waktu DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data log: " + ex.Message);
            }
            finally
            {
                conn.Close();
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

                    //simpan data log 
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

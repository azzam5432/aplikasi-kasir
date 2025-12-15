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
using System.Windows.Forms.DataVisualization.Charting;

namespace tugas_kp_1
{
    public partial class admin3 : Form
    {
        private int user;
        SqlConnection conn = new SqlConnection("Data Source=lenovo\\SQLEXPRESS;Initial Catalog=kp1;Integrated Security=True");
        public admin3(int userId)
        {
            InitializeComponent();
            user = userId;
            LoadChart();

        }
        private void LoadChart()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string query = @"
            SELECT 
                t.tanggal,
                SUM(d.subtotal) AS total_penjualan
            FROM tbl_detail_transaksi d
            INNER JOIN tbl_transaksi t
                ON d.transaksi_id = t.transaksi_id
            GROUP BY t.tanggal
            ORDER BY t.tanggal ASC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                conn.Close();

                // Reset chart
                chart1.Series.Clear();
                chart1.ChartAreas.Clear();

                ChartArea CA = new ChartArea();
                chart1.ChartAreas.Add(CA);

                Series series = new Series("Total Penjualan");
                series.ChartType = SeriesChartType.Column; // Bar chart
                series.XValueType = ChartValueType.Date;

                chart1.Series.Add(series);

                foreach (DataRow row in dt.Rows)
                {
                    DateTime tgl = Convert.ToDateTime(row["tanggal"]);
                    decimal total = Convert.ToDecimal(row["total_penjualan"]);

                    chart1.Series["Total Penjualan"]
                                   .Points.AddXY(tgl.ToString("dd-MM-yyyy"), total);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan chart: " + ex.Message);
            }
        }


        private void admin3_Load(object sender, EventArgs e)
        {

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

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadChartByDate();
        }
        private void LoadChartByDate()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string query = @"
            SELECT 
                t.tanggal,
                SUM(d.subtotal) AS total_penjualan
            FROM tbl_detail_transaksi d
            INNER JOIN tbl_transaksi t
                ON d.transaksi_id = t.transaksi_id
            WHERE CONVERT(date, t.tanggal) = @tgl
            GROUP BY t.tanggal";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tgl", dateTimePicker1.Value.Date);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                conn.Close();

                chart1.Series["Total Penjualan"].Points.Clear();

                if (dt.Rows.Count > 0)
                {
                    decimal total = Convert.ToDecimal(dt.Rows[0]["total_penjualan"]);

                    chart1.Series["Total Penjualan"]
                                  .Points.AddXY(dateTimePicker1.Value.ToString("dd-MM-yyyy"), total);
                }
                else
                {
                    MessageBox.Show("Tidak ada transaksi pada tanggal ini.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal filter chart: " + ex.Message);
            }
        }

        
    }
}

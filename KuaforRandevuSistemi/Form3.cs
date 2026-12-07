using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace KuaforRandevuSistemi
{
    public partial class Form3 : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-RNELQQI\\SQL2025;Initial Catalog=KuaforRandevu;Integrated Security=True;TrustServerCertificate=True");
        public Form3()
        {
           
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            baglanti.Open();
           SqlCommand komut = new SqlCommand("SELECT * FROM TBLCALISAN", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr["AD"] +" " + dr["SOYAD"]);
            }

            baglanti.Close();


            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("SELECT * FROM TBLMUSTERI", baglanti);
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                comboBox2.Items.Add(dr2["AD"] +" " + dr2["SOYAD"]);
            }
            baglanti.Close();

            button1.Click += saat_Click;
            button2.Click += saat_Click;
            button3.Click += saat_Click;
            button4.Click += saat_Click;
            button5.Click += saat_Click;
            button6.Click += saat_Click;
            button7.Click += saat_Click;
            button8.Click += saat_Click;

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM RANDEVUID", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void saat_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (comboBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("Çalışan ve müşteri seçin");
                return;
            }

            // Saat dolu mu?
            baglanti.Open();
            SqlCommand kontrol = new SqlCommand("SELECT * FROM RANDEVUID WHERE CALISANID=(SELECT CALISANID FROM TBLCALISAN WHERE AD+' '+SOYAD=@p1) AND TARIH=@p2 AND SAAT=@p3", baglanti);
            kontrol.Parameters.AddWithValue("@p1", comboBox1.Text);
            kontrol.Parameters.AddWithValue("@p2", dateTimePicker1.Value.Date);
            kontrol.Parameters.AddWithValue("@p3", btn.Text);
            SqlDataReader dr = kontrol.ExecuteReader();
            if (dr.Read())
            {
                MessageBox.Show("Bu saat dolu");
                baglanti.Close();
                return;
            }
            baglanti.Close();

            // Boşsa kaydet
            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO RANDEVUID (CALISANID, MUSTERIID, TARIH, SAAT) VALUES ((SELECT CALISANID FROM TBLCALISAN WHERE AD+' '+SOYAD=@p1), (SELECT MUSTERIID FROM TBLMUSTERI WHERE AD+' '+SOYAD=@p2), @p3, @p4)", baglanti);
            komut.Parameters.AddWithValue("@p1", comboBox1.Text);
            komut.Parameters.AddWithValue("@p2", comboBox2.Text);
            komut.Parameters.AddWithValue("@p3", dateTimePicker1.Value.Date);
            komut.Parameters.AddWithValue("@p4", btn.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show(btn.Text + " randevusu alındı");

            // Listeyi yenile
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM RANDEVUID", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}

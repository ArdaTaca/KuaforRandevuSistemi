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
    public partial class Form2 : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-RNELQQI\\SQL2025;Initial Catalog=KuaforRandevu;Integrated Security=True;TrustServerCertificate=True");

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           ;
            if (txtCalisanAd.Text == "" || txtCalsanSoyad.Text=="")
            {
                MessageBox.Show("BOŞ GİRİLEMEZ");
                return; 
            }
            baglanti.Open();

            SqlCommand komut = new SqlCommand("INSERT INTO TBLCALISAN (AD,SOYAD ) VALUES (@P1, @P2)", baglanti);
            komut.Parameters.AddWithValue("@P1", txtCalisanAd.Text);
            komut.Parameters.AddWithValue("@P2", txtCalsanSoyad.Text);
            komut.ExecuteNonQuery();

            MessageBox.Show("Kayıt Başarılı");
            baglanti.Close();


            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLCALISAN", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            txtCalisanAd.Clear();
            txtCalsanSoyad.Clear();


        }

        private void Form2_Load(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLCALISAN", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;



            SqlDataAdapter da2 = new SqlDataAdapter("SELECT * FROM TBLCALISAN", baglanti);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtMusteriAd.Text == "" || txtMusteriSoyad.Text == "")
            {
                MessageBox.Show("BOŞ GİRİLEMEZ");   return;


            }
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("INSERT INTO TBLMUSTERI (AD,SOYAD,TELEFON ) VALUES (@P1, @P2, @P3)", baglanti);
            komut2.Parameters.AddWithValue("@P1", txtMusteriAd.Text);
            komut2.Parameters.AddWithValue("@P2", txtMusteriSoyad.Text);
            komut2.Parameters.AddWithValue("@P3", txtMusteriTelefon.Text);
            komut2.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kayıt Başarılı");


            SqlDataAdapter da2 = new SqlDataAdapter("SELECT * FROM TBLMUSTERI", baglanti);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;

        }
    }
}

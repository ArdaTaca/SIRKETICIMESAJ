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

namespace SIRKETICIMESAJ
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=SirketMesaj;Integrated Security=True;TrustServerCertificate=True");
        public string kullaniciID;
        public string adSOYAD;
        int eskiSayi= 0;


        private void Form2_Load(object sender, EventArgs e)
        {
            label1.Text = "Hoşgeldiniz " + adSOYAD;
            baglanti.Open();
           //gelen kutusu

            SqlDataAdapter da = new SqlDataAdapter("execute GelenKutusu @p1", baglanti);
            da.SelectCommand.Parameters.AddWithValue("@p1", kullaniciID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            //giden kutusu
            SqlDataAdapter da2 = new SqlDataAdapter("execute GidenKutusu @p1", baglanti);
            da2.SelectCommand.Parameters.AddWithValue("@p1", kullaniciID);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;

            //okunmamıi mesaj sayısı

            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM TBLMESAJ WHERE ALICIID=@p1 AND OKUNDU=0", baglanti);
            komut.Parameters.AddWithValue("@p1", kullaniciID);
            eskiSayi = (int)komut.ExecuteScalar();

            //kime comboboxı (kendisi hariç), sadece ilk açılışta doldur
            if (comboBox1.DataSource == null)
            {
                SqlDataAdapter da3 = new SqlDataAdapter("SELECT KULLANICIID, AD + ' ' + SOYAD AS ADSOYAD FROM TBLKULLANICI WHERE KULLANICIID<>@p1", baglanti);
                da3.SelectCommand.Parameters.AddWithValue("@p1", kullaniciID);
                DataTable dt3 = new DataTable();
                da3.Fill(dt3);
                comboBox1.DisplayMember = "ADSOYAD";
                comboBox1.ValueMember = "KULLANICIID";
                comboBox1.DataSource = dt3;
            }
            baglanti.Close();
            label2.Text = "Okunmamış Mesaj Sayısı: " + eskiSayi.ToString();
            timer1.Start();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); 

        }

        //mesaj gönder
        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO TBLMESAJ (GONDERENID, ALICIID, KONU, ICERIK, TARIH, OKUNDU) VALUES (@p1, @p2, @p3, @p4, GETDATE(), 0)", baglanti);
            komut.Parameters.AddWithValue("@p1", kullaniciID);
            komut.Parameters.AddWithValue("@p2", comboBox1.SelectedValue);
            komut.Parameters.AddWithValue("@p3", textBox2.Text);
            komut.Parameters.AddWithValue("@p4", textBox3.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Mesaj gönderildi");
            textBox2.Text = "";
            textBox3.Text = "";
            Form2_Load(sender, e);
        }
        //gelen mesaja çift tıkla okundu olasun

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            textBox1.Text = dataGridView1.Rows[secilen].Cells["ICERIK"].Value.ToString();

            baglanti.Open();
            SqlCommand komut = new SqlCommand("UPDATE TBLMESAJ SET OKUNDU=1 WHERE MESAJID=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", dataGridView1.Rows[secilen].Cells["MESAJID"].Value);
            komut.ExecuteNonQuery();
            baglanti.Close();
            Form2_Load(sender, e);
        }

        //okunmamış mesajlar kalın yazılsın
        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (satir.Cells["OKUNDU"].Value.ToString() != "True")
                {
                    satir.DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                }
            }
        }

        //giden mesaja çift tıkla içeriği göster
        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView2.SelectedCells[0].RowIndex;
            textBox1.Text = dataGridView2.Rows[secilen].Cells["ICERIK"].Value.ToString();
        }

      
        }
    }
}

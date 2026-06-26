using MaterialSkin.Controls;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace muhasebeb
{
    public partial class FrmGiris : MaterialForm
    {
        private async Task<int> Sorgula()
        {
            using (HttpClient client = new HttpClient())
            {
                 string url = $"http://207.154.230.96:3000/mm_hesaplar?k_adi={txt_k_adi.Text}&sifre={txt_sifre.Text}";
                var response = await client.GetStringAsync(url);
                var kullanicilar = JsonConvert.DeserializeObject<List<Kullanici>>(response);
                if (kullanicilar == null || kullanicilar.Count == 0)
                    return 1;
                Kullanici.Current = kullanicilar.First();
                return 0;
            }
        }
        public FrmGiris()
        {
            InitializeComponent();
        }
        private void FrmGiris_Load(object sender, EventArgs e)
        {
            
        }

        private void FrmGiris_Shown(object sender, EventArgs e)
        {
            txt_k_adi.Hint = "Kullanıcı Adı...";
            txt_sifre.Hint = "Şifre...";
            txt_sifre.UseSystemPasswordChar = true;
        }

        private async void materialFlatButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_k_adi.Text) || string.IsNullOrEmpty(txt_sifre.Text))
                MessageBox.Show("Giriş bilgilerinizi boş bırakamazsınız!", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                int sonuc = await Sorgula();
                if (sonuc == 1)
                    MessageBox.Show("Kullanıcı adı ya da şifre hatalı! Lütfen tekrar deneyiniz", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    MessageBox.Show("Giriş başarılı! Programa yönlendiriliyorsunuz...", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    FrmAnasayfa frm = new FrmAnasayfa();
                    frm.Show();
                }
            }
        }
    }
}

public class Kullanici
{
    public string k_adi { get; set; }
    public string sifre { get; set; }
    public string isim { get; set; }
    public string soyisim { get; set; }
    public string firma_isim { get; set; }
    public int firma_id { get; set; }
    public string firma_kodu { get; set; }

    public static Kullanici Current { get; set; }
}
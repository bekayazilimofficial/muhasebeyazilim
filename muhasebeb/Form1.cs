using MaterialSkin.Controls;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace muhasebeb
{
    public partial class Form1 : MaterialForm
    {

        bool güncellemeModu = false;
        string name = "BEKA Yazılım";
        int musteri_id;
        string firma_id = Kullanici.Current.firma_id.ToString();
        bool duplicateTelkontrol = false;
        public Form1()
        {
            InitializeComponent();
        }

        private async Task getir()
        {

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    listView1.Items.Clear();
                    string filtre = textBox1.Text.ToString();
                    string url = $"http://207.154.230.96:3000/faturalar/{Kullanici.Current.firma_isim}";
                    var response = await client.GetStringAsync(url);

                    // JSON'u C# objesine çeviriyoruz
                    var faturalar = JsonConvert.DeserializeObject<List<Faturalar>>(response);
                    // ListView'e ekle
                    foreach (var f in faturalar)
                    {
                        ListViewItem item = new ListViewItem(f.id.ToString());
                        item.SubItems.Add(f.ad_soyad.ToString());
                        item.SubItems.Add(f.telefon.ToString());
                        item.SubItems.Add(f.firma_isim.ToString());
                        item.SubItems.Add(f.olusturulma_tarihi.ToString());
                        item.SubItems.Add(f.tutar.ToString());
                        item.SubItems.Add(f.aciklama.ToString());
                        item.SubItems.Add(f.fatura_no.ToString());
                        item.SubItems.Add(f.kdv_orani.ToString());
                        item.SubItems.Add(f.kdv_tutar.ToString());
                        item.SubItems.Add(f.fatura_odeme_tarihi.ToString());
                        item.SubItems.Add(f.odeme_durumu.ToString());
                        listView1.Items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }

        }

        private async Task getir_musteri_isim()
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"http://207.154.230.96:3000/musteriler/bycompany/{firma_id}";
                var resp = await client.GetStringAsync(url);
                var isimler = JsonConvert.DeserializeObject<List<MusteriP>>(resp);
                foreach (var i in isimler)
                {
                    cmb_isimler.Items.Add(i.ad_soyad.ToString());
                }
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await getir();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            txtTutar.Hint = "0.00";
            lblMerhaba.Text = $"Hoşgeldiniz {Kullanici.Current.isim} {Kullanici.Current.soyisim} Firma kodu : {Kullanici.Current.firma_kodu}";
            listView1.FullRowSelect = true;
            btnEG.Text = "Ekle";
            pictureBox1.Image = Image.FromFile(Path.Combine(Application.StartupPath, @"..\..\Kaynaklar\remove.png"));
            pictureBox2.Image = Image.FromFile(Path.Combine(Application.StartupPath, @"..\..\Kaynaklar\cleaning.png"));
            txtFirma.Text = Kullanici.Current.firma_isim;
            txtOlusTarihi.Text = DateTime.Now.Date.ToString("dd-MM-yyyy");
            comboBox2.SelectedIndex = 0;
            comboBox2.Visible = false;
            await getir();
            await getir_musteri_isim();

        }

        private void lblMerhaba_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Kullanici.Current.isim);
        }


        public async Task<int> musteri_id_getir(string url)
        {
            using (var client = new HttpClient())
            {
                var res = await client.GetStringAsync(url);
                var data = JsonConvert.DeserializeObject<List<Musteri>>(res);
                return data[0].id;

            }
        }

        public async Task<string> musteri_tel_getir(string url)
        {
            using (var client = new HttpClient())
            {
                var res = await client.GetStringAsync(url);
                var data = JsonConvert.DeserializeObject<List<Musteri>>(res);
                if (data.Count > 1)
                {
                    MessageBox.Show($"Bu isme ait ({cmb_isimler.Text}) 1'den fazla müşteri bulundu. Açılacak olan ekrandan seçim yapınız.", name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    using (FiltreleMusteri frm = new FiltreleMusteri(cmb_isimler.Text.ToString()))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            return frm.dtelefon;
                        }
                        else
                        {
                            MessageBox.Show("İşlem iptal edildi.", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return string.Empty;
                        }
                    }
                }
                return data[0].telefon.ToString();

            }
        }
        bool is_listview;
        private async void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                duplicateTelkontrol = true;
                is_listview = true;
                güncellemeModu = true;
                cmb_isimler.Enabled = false;
                btnEG.Text = "Güncelle";
                ListViewItem secilen = listView1.SelectedItems[0];
                txtId.Text = secilen.SubItems[0].Text.ToString();
                cmb_isimler.Text = secilen.SubItems[1].Text;
                txtTelefon.Text = secilen.SubItems[2].Text;
                txtFirma.Text = secilen.SubItems[3].Text;
                txtOlusTarihi.Text = secilen.SubItems[4].Text;
                txtTutar.Text = secilen.SubItems[5].Text;
                richTextBox1.Text = secilen.SubItems[6].Text;
                txtFaturaNo.Text = secilen.SubItems[7].Text;
                txtKdvOrani.Text = secilen.SubItems[8].Text;
                txtKdvTutari.Text = secilen.SubItems[9].Text;
                txtToplamTutar.Text = (decimal.Parse(secilen.SubItems[5].Text) + decimal.Parse(secilen.SubItems[9].Text)).ToString();
                dateTimePicker1.Text = secilen.SubItems[10].Text;
                comboBox1.Text = secilen.SubItems[11].Text;
                musteri_id = await musteri_id_getir($"http://207.154.230.96:3000/musteriler/byname/{secilen.SubItems[2].Text}");
                duplicateTelkontrol = false;
                is_listview = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtId.Text))
            {
                txtId.Text = "";
                güncellemeModu = false;
                btnEG.Text = "Ekle";
                cmb_isimler.Enabled = true;
            }
            else
            {
                MessageBox.Show("ID alanı boş.", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        async Task tahsilat()
        {
            using (var client = new HttpClient())
            {
                var dto = new
                {
                    firma_id = Kullanici.Current.firma_id,
                    fatura_no = txtFaturaNo.Text,
                    odeme_tarihi = DateTime.Now.Date.ToString("yyyy-MM-dd"),
                    odeme_tutari = decimal.Parse(txtToplamTutar.Text),
                    odeme_yontemi = comboBox2.SelectedItem.ToString(),
                    aciklama = richTextBox1.Text
                };
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var request =  client.PostAsync("http://207.154.230.96:3000/tahsilatlar", content).Result;
               if (request.IsSuccessStatusCode)
                    MessageBox.Show("Fatura 'Ödendi' olarak güncellendi ve 'Tahsilatlar' bölümüne eklendi!", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    var body = request.Content.ReadAsStringAsync().Result;
                    MessageBox.Show($"Güncelleme başarısız: {request.StatusCode}\n{body}", name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                await getir();


            }
        }

        async Task güncelleme()
        {
            using (var client = new HttpClient())
            {
                var dto = new
                {
                    musteri_id = musteri_id.ToString(),
                    firma_id = Kullanici.Current.firma_id,
                    olusturulma_tarihi = DateTime.Parse(txtOlusTarihi.Text),
                    tutar = decimal.Parse(txtTutar.Text),
                    aciklama = richTextBox1.Text,
                    fatura_no = txtFaturaNo.Text,
                    kdv_orani = decimal.Parse(txtKdvOrani.Text),
                    kdv_tutar = decimal.Parse(txtKdvTutari.Text),
                    fatura_odeme_tarihi = DateTime.Parse(dateTimePicker1.Text),
                    odeme_durumu = comboBox1.Text
                };

                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"http://207.154.230.96:3000/faturalar/{txtId.Text}")
                {
                    Content = content
                };
                var response = client.SendAsync(request).Result;
                await getir();
                if(comboBox1.SelectedIndex == 1)
                {
                    await tahsilat();
                    return;
                }
                if (response.IsSuccessStatusCode)
                    MessageBox.Show("Fatura başarıyla güncellendi!", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    var body = response.Content.ReadAsStringAsync().Result;
                    MessageBox.Show($"Güncelleme başarısız: {response.StatusCode}\n{body}", name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
        }



        public async Task ekleme()
        {
            var handler = new HttpClientHandler()
            {
                AllowAutoRedirect = true
            };
            using (var client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.ExpectContinue = false;
                var dto = new
                {
                    musteri_id = musteri_id,
                    firma_id = Kullanici.Current.firma_id,
                    olusturulma_tarihi = DateTime.Parse(txtOlusTarihi.Text),
                    tutar = decimal.Parse(txtTutar.Text),
                    aciklama = richTextBox1.Text,
                    fatura_no = txtFaturaNo.Text,
                    kdv_orani = decimal.Parse(txtKdvOrani.Text),
                    kdv_tutar = decimal.Parse(txtKdvTutari.Text),
                    fatura_odeme_tarihi = DateTime.Parse(dateTimePicker1.Text),
                    odeme_durumu = comboBox1.Text
                };
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("http://207.154.230.96:3000/faturalar", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Fatura başarıyla eklendi!", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    temizle();
                }
                else
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ekleme başarısız: {response.StatusCode}\n{body}", name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                await getir();

            }

        }
        private async void btnEG_Click(object sender, EventArgs e)
        {

            if (güncellemeModu)
            {
                await güncelleme();
            }
            else
            {
                await ekleme();
            }
        }



        private void materialLabel16_Click(object sender, EventArgs e)
        {
            MusteriEkle frm = new MusteriEkle();
            frm.Show();
        }

        private async Task<string> sonfatura(string url)
        {
            using (var client = new HttpClient())
            {
                var res = await client.GetStringAsync(url);
                var data = JsonConvert.DeserializeObject<JArray>(res);
                string no = data[0]["fatura_no"].ToString();
                no = no.Substring(no.LastIndexOf('-') + 1);
                no = (int.Parse(no) + 1).ToString("D4");
                return no;
            }
        }

        private async void cmb_isimler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (duplicateTelkontrol || is_listview)
                return;
            txtTelefon.Text = await musteri_tel_getir($"http://207.154.230.96:3000/musteriler/getphone/{cmb_isimler.SelectedItem.ToString()}");
            txtKdvOrani.Text = "20,00";
            musteri_id = await musteri_id_getir($"http://207.154.230.96:3000/musteriler/byname/{txtTelefon.Text}");

            string no = await sonfatura($"http://207.154.230.96:3000/faturalar/getlast/{Kullanici.Current.firma_id}");

            txtFaturaNo.Text = $"{Kullanici.Current.firma_kodu}-{DateTime.Now.Year}-{no}";


        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
                MessageBox.Show("Lütfen silmek istediğiniz faturayı seçin.", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                if (MessageBox.Show("Bu işlem geri alınamaz yine de silmek istediğinizden emin misiniz?", name, MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    using (var client = new HttpClient())
                    {
                        var response = await client.DeleteAsync($"http://207.154.230.96:3000/faturalar/{txtId.Text}");
                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Fatura başarıyla silindi!", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            temizle();
                        }
                        else
                        {
                            var body = await response.Content.ReadAsStringAsync();
                            MessageBox.Show($"Silme işlemi başarısız: {response.StatusCode}\n{body}", name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        await getir();
                    }
                }
            }
        }

        void temizle()
        {
            is_listview = true;
            btnEG.Text = "Ekle";
            güncellemeModu = false;
            cmb_isimler.Enabled = true;
            txtId.Text = "";
            cmb_isimler.SelectedIndex = -1;
            txtTelefon.Text = "";
            txtFirma.Text = "";
            txtOlusTarihi.Text = "";
            txtTutar.Text = "";
            richTextBox1.Text = "";
            txtFaturaNo.Text = "";
            txtKdvOrani.Text = "";
            txtKdvTutari.Text = "";
            txtToplamTutar.Text = "";
            dateTimePicker1.Text = "";
            comboBox1.SelectedIndex = -1;
            is_listview = false;
        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            temizle();
        }

        private void txtTutar_Click(object sender, EventArgs e)
        {

        }

        private void txtTutar_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtTutar.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double tutar) && double.TryParse(txtKdvOrani.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double kdvOrani))
            {
                double kdvTutar = tutar * kdvOrani / 100.0;
                txtKdvTutari.Text = kdvTutar.ToString("F2", CultureInfo.CurrentCulture);
                txtToplamTutar.Text = (tutar + kdvTutar).ToString("F2", CultureInfo.CurrentCulture);
            }
            else
            {
                txtKdvTutari.Text = "0.00";
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            temizle();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 1)
                comboBox2.Visible = true;

            else
                comboBox2.Visible = false;
        }
    }

    public class MusteriP
    {
        public string ad_soyad { get; set; }
    }
    public class Musteri
    {
        public int id { get; set; }
        public string ad_soyad { get; set; }
        public string telefon { get; set; }
        public string email { get; set; }
        public string adres { get; set; }
        public string firma_isim { get; set; }
    }

    public class Firmalar
    {
        public int id { get; set; }
        public string firma_isim { get; set; }
        public int vergi_no { get; set; }
        public int max_mm_sayisi { get; set; }
        public DateTime kayit_zamani { get; set; }
        public DateTime son_odeme_tarihi { get; set; }
        public string lisans { get; set; }
    }

    public class Faturalar
    {
        public int id { get; set; }
        public string ad_soyad { get; set; }
        public string telefon { get; set; }
        public string firma_isim { get; set; }
        public DateTime olusturulma_tarihi { get; set; }
        public decimal tutar { get; set; }
        public string aciklama { get; set; }
        public string fatura_no { get; set; }
        public decimal kdv_orani { get; set; }
        public decimal kdv_tutar { get; set; }
        public DateTime fatura_odeme_tarihi { get; set; }
        public string odeme_durumu { get; set; }
    }
}

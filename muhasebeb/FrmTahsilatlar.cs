using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin.Controls;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net;
using System.IO;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Threading;
using MaterialSkin;

namespace muhasebeb
{
    public partial class FrmTahsilatlar : MaterialForm
    {
        public FrmTahsilatlar()
        {
            InitializeComponent();
        }

        bool ekleme = true;
        bool bitir = false;
        private void FrmTahsilatlar_Load(object sender, EventArgs e)
        {
            btnEG.Text = "EKLE";
            txtfirmaisim.Text = Kullanici.Current.firma_isim;
            pictureBox1.Image = Image.FromFile(Path.Combine(Application.StartupPath, @"../../Kaynaklar/remove.png"));
            pictureBox2.Image = Image.FromFile(Path.Combine(Application.StartupPath, @"../../Kaynaklar/cleaning.png"));
            helper.StyleListView(listView1);
            using (var client = new HttpClient())
            {
                var response = client.GetAsync($"http://207.154.230.96:3000/tahsilatlar/{Kullanici.Current.firma_id}").Result;
                var result = JsonConvert.DeserializeObject<List<Tahsilat>>(response.Content.ReadAsStringAsync().Result);
                foreach (var tahsilat in result)
                {
                    ListViewItem item = new ListViewItem(tahsilat.id.ToString());
                    item.SubItems.Add(tahsilat.firma_isim.ToString());
                    item.SubItems.Add(tahsilat.fatura_no.ToString());
                    item.SubItems.Add(tahsilat.odeme_tarihi.ToString("yyyy-MM-dd"));
                    item.SubItems.Add(tahsilat.odeme_tutari.ToString("F2"));
                    item.SubItems.Add(tahsilat.odeme_yontemi.ToString());
                    item.SubItems.Add(tahsilat.aciklama.ToString());
                    listView1.Items.Add(item);
                }
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {

        }

        private void listView1_Click(object sender, EventArgs e)
        {
            ekleme = false;
            btnEG.Text = "GÜNCELLE";
            ListViewItem item = listView1.SelectedItems[0];
            txtid.Text = item.SubItems[0].Text;
            txtfirmaisim.Text = item.SubItems[1].Text;
            txtfaturano.Text = item.SubItems[2].Text;
            dateTimePicker1.Text = item.SubItems[3].Text;
            txtodemetutari.Text = item.SubItems[4].Text;
            comboBox1.Text = item.SubItems[5].Text;
            richTextBox1.Text = item.SubItems[6].Text;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            ekleme = true;
            btnEG.Text = "EKLE";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtfirmaisim.Clear();
            txtfaturano.Clear();
            dateTimePicker1.Text = "";
            txtodemetutari.Clear();
            comboBox1.SelectedIndex = -1;
            richTextBox1.Clear();

        }

        private async Task fill_data(string fatura_no)
        {
            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"http://207.154.230.96:3000/faturalar/getfatura/{fatura_no}");
                var fatura = JsonConvert.DeserializeObject<List<Faturalar>>(response.Content.ReadAsStringAsync().Result);
                foreach (var f in fatura)
                {
                    txtfaturano.Text = f.fatura_no;
                    txtodemetutari.Text = (Convert.ToDouble(f.tutar) + Convert.ToDouble(f.kdv_tutar)).ToString();                
                }
            }
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

  
        private async Task tahsilat_sil()
        {
            using (var client = new HttpClient())
            {
                var response = await client.DeleteAsync($"http://207.154.230.96:3000/tahsilatlar?id={txtid.Text}&fatura_no={txtfaturano.Text}");
                if(response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tahsilat başarıyla silindi", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await getir();
                }
                else
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Tahsilat silinirken bir hata oluştu >> {response.StatusCode}\n{body}", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bu faturayı tahsilatlardan kaldırmak istediğinize emin misiniz?", "BEKA Yazılım", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                await tahsilat_sil();
            }
        }

        private async Task getir()
        {
            listView1.Items.Clear();
            using (var client = new HttpClient())
            {
                var response = client.GetAsync($"http://207.154.230.96:3000/tahsilatlar/{Kullanici.Current.firma_id}").Result;
                var result =  JsonConvert.DeserializeObject<List<Tahsilat>>(response.Content.ReadAsStringAsync().Result);
                foreach (var tahsilat in result)
                {
                    ListViewItem item = new ListViewItem(tahsilat.id.ToString());
                    item.SubItems.Add(tahsilat.firma_isim.ToString());
                    item.SubItems.Add(tahsilat.fatura_no.ToString());
                    item.SubItems.Add(tahsilat.odeme_tarihi.ToString("yyyy-MM-dd"));
                    item.SubItems.Add(tahsilat.odeme_tutari.ToString("F2"));
                    item.SubItems.Add(tahsilat.odeme_yontemi.ToString());
                    item.SubItems.Add(tahsilat.aciklama.ToString());
                    listView1.Items.Add(item);
                }
            }

            

        }

        async Task tahsilat_ekle()
        {
            Tahsilat tahsilat = new Tahsilat
            {
                firma_id = Kullanici.Current.firma_id,
                firma_isim = txtfirmaisim.Text,
                fatura_no = txtfaturano.Text,
                odeme_tutari = Convert.ToDecimal(txtodemetutari.Text),
                odeme_tarihi = dateTimePicker1.Value,
                odeme_yontemi = comboBox1.Text,
                aciklama = richTextBox1.Text
            };
            MessageBox.Show($"Firma isim : {tahsilat.firma_isim}\nFatura no : {tahsilat.fatura_no}\nTutar : {tahsilat.odeme_tutari}\nYöntem : {tahsilat.odeme_yontemi}");
            using (var client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(tahsilat);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("http://207.154.230.96:3000/tahsilatlar", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tahsilat başarıyla eklendi", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await getir();
                    return;
                }
                else
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Tahsilat eklenirken bir hata oluştu >> {response.StatusCode}\n{body}", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            
        }
        async Task tahsilat_guncelle(int id)
        {
            Tahsilat tahsilat = new Tahsilat
            {
                id = Convert.ToInt32(txtid.Text),
                firma_id = Kullanici.Current.firma_id,
                firma_isim = txtfirmaisim.Text,
                fatura_no = txtfaturano.Text,
                odeme_tutari = Convert.ToDecimal(txtodemetutari.Text),
                odeme_tarihi = dateTimePicker1.Value,
                odeme_yontemi = comboBox1.Text,
                aciklama = richTextBox1.Text
            };

            using (var client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(tahsilat);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var req = new HttpRequestMessage(new HttpMethod("PATCH"), $"http://207.154.230.96:3000/tahsilatlar/{id}")
                {
                    Content = content
                };
                var response = client.SendAsync(req).Result;
                await getir();
                if(response.IsSuccessStatusCode)
                    MessageBox.Show("Tahsilat başarıyla güncellendi", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Tahsilat güncellenirken bir hata oluştu >> {response.StatusCode}\n{body}", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private async void btnEG_Click(object sender, EventArgs e)
        {
            if (bitir)
            {
                await tahsilat_ekle();
                bitir = false;
            }
            else if (ekleme && !bitir)
            {
                
                FaturalariGoster faturalariGoster = new FaturalariGoster(txtfirmaisim.Text);
                if (faturalariGoster.ShowDialog() == DialogResult.OK)
                {
                    if (MessageBox.Show($"Bu fatura ({faturalariGoster.dfatura_no}) üzerinden işleme devam edilecek. Onaylıyor musunuz?", "BEKA Yazılım", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        await fill_data(faturalariGoster.dfatura_no);
                        txtfaturano.Text = faturalariGoster.dfatura_no;
                        btnEG.Text = "TAMAMLA";
                        bitir = true;
                    }
                    else
                    {
                        MessageBox.Show("İşlem iptal edildi.", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }

            }

            else if(!ekleme)
            {
                await tahsilat_guncelle(Convert.ToInt32(txtid.Text));
                ekleme = true;
                btnEG.Text = "EKLE";
            }
        }

      
        private void materialLabel8_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfaturano.Text))
                MessageBox.Show("Lütfen önce bir fatura seçin.", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    public class Tahsilat
    {
        public int id { get; set; }
        public int firma_id { get; set; }
        public string firma_isim { get; set; }
        public string fatura_no { get; set; }
        public decimal odeme_tutari { get; set; }
        public DateTime odeme_tarihi { get; set; }
        public string aciklama { get; set; }
        public string odeme_yontemi { get; set; }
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


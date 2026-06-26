using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using MaterialSkin.Controls;
using System.Net;
using System.Net.Http;
using System.IO;
using System.Web.Configuration;
using System.Web.Script.Serialization;

namespace muhasebeb
{

   
    public partial class MusteriEkle : MaterialForm
    {
        public MusteriEkle()
        {
            InitializeComponent();
        }
        int f_id = Kullanici.Current.firma_id;
        bool guncellememodu = false;
        private async Task getir()
        {
            listView1.Items.Clear();
            using (HttpClient client = new HttpClient())
            {
                string url = $"http://207.154.230.96:3000/musteriler/byid/{Kullanici.Current.firma_id}";
                var resp = await client.GetAsync(url);
                var musteriler = JsonConvert.DeserializeObject<List<Musterii>>(await resp.Content.ReadAsStringAsync());
                foreach (var m in musteriler)
                {
                    ListViewItem item = new ListViewItem(m.id.ToString());
                    item.SubItems.Add(m.ad_soyad.ToString());
                    item.SubItems.Add(m.telefon.ToString());
                    item.SubItems.Add(m.email.ToString());
                    item.SubItems.Add(m.adres.ToString());
                    item.SubItems.Add(m.firma_isim.ToString());
                    listView1.Items.Add(item);
                }

            }
        }

        private async void MusteriEkle_Load(object sender, EventArgs e)
        {
           helper.StyleListView(listView1);
            listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            pictureBox1.Image = Image.FromFile(Path.Combine(Application.StartupPath, @"../../Kaynaklar/remove.png"));
            await getir();
        }

        private void materialLabel1_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel2_Click(object sender, EventArgs e)
        {

        }
        public async Task musteri_ekle()
        {
            var handler = new HttpClientHandler()
            {
                AllowAutoRedirect = true
            };
            using (var client = new HttpClient(handler))
            {
                client.DefaultRequestHeaders.ExpectContinue = false;
                ServicePointManager.Expect100Continue = false;
                var dto = new
                {
                    ad_soyad = txtadsoyad.Text,
                    telefon = txttelefon.Text,
                    email = txtmail.Text,
                    adres = txtadres.Text,
                    firma_id = f_id
                };

                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await client.PostAsync("http://207.154.230.96:3000/musteriler", content);
                
                if(response.IsSuccessStatusCode)
                    MessageBox.Show("✅ Müşteri başarıyla eklendi!", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"⚠️ Ekleme başarısız: {response.StatusCode}\n{body}", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                await getir();
            }
        }

        public async Task musteri_guncelle()
        {
            using (var client = new HttpClient())
            {
                var dto = new
                {
                    ad_soyad = txtadsoyad.Text,
                    telefon = txttelefon.Text,
                    email = txtmail.Text,
                    adres = txtadres.Text,
                    firma_id = f_id
                };

                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"http://207.154.230.96:3000/musteriler/{txtId.Text}")
                {
                    Content = content
                };
                var response = await client.SendAsync(request);
                if(response.IsSuccessStatusCode)
                     MessageBox.Show("✅ Müşteri başarıyla güncellendi!", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"⚠️ Güncelleme başarısız: {response.StatusCode}\n{body}", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                await getir();
            }
        }
        private async void materialRaisedButton1_Click(object sender, EventArgs e)
        {
            if(guncellememodu)
            {
                await musteri_guncelle();

            }
            else
                await musteri_ekle();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            guncellememodu = true;
            materialRaisedButton1.Text = "GÜNCELLE";

            if (listView1.SelectedItems.Count > 0)
            {
                txtId.Text = listView1.SelectedItems[0].SubItems[0].Text;
                txtadsoyad.Text = listView1.SelectedItems[0].SubItems[1].Text;
                txttelefon.Text = listView1.SelectedItems[0].SubItems[2].Text;
                txtmail.Text = listView1.SelectedItems[0].SubItems[3].Text;
                txtadres.Text = listView1.SelectedItems[0].SubItems[4].Text;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
                MessageBox.Show("ID alanı boş.", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                txtId.Text = string.Empty;
                guncellememodu = false;
                materialRaisedButton1.Text = "EKLE";
            }
        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtId.Text))
                MessageBox.Show("Lütfen silinecek müşteriyi seçiniz.", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                if (MessageBox.Show("Bu işlem geri alınamaz yine de silmek istediğinizden emin misiniz?", "BEKA Yazılım", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    using (var client = new HttpClient())
                    {
                        var response = await client.DeleteAsync($"http://207.154.230.96:3000/musteriler/{txtId.Text}");
                        if(response.IsSuccessStatusCode)
                            MessageBox.Show("✅ Müşteri başarıyla silindi!", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                        {
                            var body = await response.Content.ReadAsStringAsync();
                            MessageBox.Show($"⚠️ Silme işlemi başarısız: {response.StatusCode}\n{body}", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        await getir();
                    }
                }
            }
        }
    }
}

public class  Musterii
{
    public int id { get; set; }
    public string ad_soyad { get; set; }
    public string telefon { get; set; }
    public string email { get; set; }
    public string adres { get; set; }
    public string firma_isim { get; set; }

}
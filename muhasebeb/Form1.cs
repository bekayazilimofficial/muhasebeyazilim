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
using System.Security.Cryptography.X509Certificates;
using ClosedXML.Excel;
using Guna.UI2.WinForms;
namespace muhasebeb
{


    public partial class Form1 : MaterialForm
    {

        bool aramaModu = false;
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
                    guna2DataGridView1.Rows.Clear();

                    string url = $"http://207.154.230.96:3000/faturalar/{Kullanici.Current.firma_isim}";
                    var response = await client.GetStringAsync(url);

                    // JSON'u C# objesine çeviriyoruz
                    var faturalar = JsonConvert.DeserializeObject<List<Faturalar>>(response);
                    // ListView'e ekle
                    foreach (var f in faturalar)
                    {
                        guna2DataGridView1.Rows.Add(
                            f.id,
                            f.ad_soyad,
                            f.telefon,
                            f.firma_isim,
                            f.olusturulma_tarihi.ToString("dd-MM-yyyy"),
                            f.tutar,
                            f.aciklama,
                            f.fatura_no,
                            f.kdv_orani.ToString("F2"),
                            f.kdv_tutar.ToString("F2"),
                            f.fatura_odeme_tarihi.ToString("dd-MM-yyyy"),
                            f.odeme_durumu
                            );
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
                cmb_isimler.Items.Add("Seçiniz");
                cmb_isimler.SelectedIndex = 0;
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
            //this.WindowState = FormWindowState.Maximized;

            txtArama.PlaceholderText = "Hızlı ara...";
            guna2DataGridView1.EnableHeadersVisualStyles = false;
            guna2DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


            guna2DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            guna2DataGridView1.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Light;
            guna2DataGridView1.RowHeadersVisible = false;
            guna2DataGridView1.AllowUserToAddRows = false;
            guna2DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            guna2DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            guna2DataGridView1.DefaultCellStyle.SelectionBackColor = Color.Blue;
            guna2DataGridView1.MultiSelect = false;
            guna2DataGridView1.ReadOnly = true;
            guna2DataGridView1.ColumnHeadersHeight = 40;
            guna2DataGridView1.ScrollBars = ScrollBars.Both;
            guna2DataGridView1.RowTemplate.Height = 35;
            for (int i = 1; i < guna2DataGridView1.Columns.Count; i++)
            {
                guna2DataGridView1.Columns[i].Width = 100;
            }
            //Font = new Font("Segoe UI", 9);
            guna2DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            guna2DataGridView1.AutoGenerateColumns = false;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            comboBox2.SelectedIndex = 0;
            BackColor = Color.FromArgb(245, 245, 245);
            txtTutar.PlaceholderText = "0.00";
            lblMerhaba.Text = $"Hoşgeldiniz {Kullanici.Current.isim} {Kullanici.Current.soyisim}";
            materialLabel17.Text = $"Firma Kodu: {Kullanici.Current.firma_kodu}";
            btnEG.Text = "Ekle";
            pictureBox1.Image = Image.FromFile(Path.Combine(Application.StartupPath, @"..\..\Kaynaklar\remove.png"));
            pictureBox2.Image = Image.FromFile(Path.Combine(Application.StartupPath, @"..\..\Kaynaklar\cleaning.png"));
            txtFirma.Text = Kullanici.Current.firma_isim;
            txtOlusTarihi.Text = DateTime.Now.Date.ToString("dd-MM-yyyy");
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

        public async Task<string> musteri_odeme_durumu_sorgula()
        {
            using (var client = new HttpClient())
            {
                var res = await client.GetStringAsync($"http://207.154.230.96:3000/tahsilatlar/odeme-yont/{txtFaturaNo.Text}");
                var odeme_yontemi = JsonConvert.DeserializeObject<Tahsilat>(res);
                if (odeme_yontemi == null)
                    return null;
                return odeme_yontemi.odeme_yontemi.ToString();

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
                var request = client.PostAsync("http://207.154.230.96:3000/tahsilatlar", content).Result;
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
                if (comboBox1.SelectedIndex == 1)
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
            if (aramaModu)
            {
                MessageBox.Show("Arama modundayken ekleme/güncelleme işlemi yapılamaz.", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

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




        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            if (aramaModu)
            {
                MessageBox.Show("Arama modundayken silme işlemi yapılamaz.", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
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
            txtTutar.Text = "";
            richTextBox1.Text = "";
            txtFaturaNo.Text = "";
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
                txtToplamTutar.Text = "0.00";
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

        public void ToExcel(System.Windows.Forms.ListView list)
        {
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Faturalar");

            for (int i = 0; i < list.Columns.Count; i++)
                ws.Cell(1, i + 1).Value = list.Columns[i].Text;
            for (int i = 0; i < list.Columns.Count; i++)
                for (int j = 0; j < list.Items[i].SubItems.Count; j++)
                    ws.Cell(i + 2, j + 1).Value = list.Items[i].SubItems[j].Text;
            wb.SaveAs("faturalar.xlsx");
            MessageBox.Show("Faturalar Excel'e aktarıldı", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void materialFlatButton1_Click(object sender, EventArgs e)
        {
            //ToExcel(listView1);
        }

        void aramaModuOzellik()
        {
            txtId.Enabled = aramaModu;
            txtTelefon.Enabled = aramaModu;
            txtOlusTarihi.Enabled = aramaModu;
            txtTutar.Enabled = aramaModu;
            txtFaturaNo.Enabled = aramaModu;
            txtToplamTutar.Enabled = aramaModu;
        }

        private void materialRaisedButton1_Click(object sender, EventArgs e)
        {
            if (aramaModu)
            {
                this.Text = "FATURALAR";
                //listView1.Items.Clear();
                getir();
                materialRaisedButton1.Text = "ARAMA MODU: KAPALI";
                aramaModu = false;
                aramaModuOzellik();
            }
            else
            {
                this.Text = "FATURALAR (ARAMA MODU)";
                materialRaisedButton1.Text = "ARAMA MODU: AÇIK";
                aramaModu = true;
                aramaModuOzellik();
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

        private void txtId_Click(object sender, EventArgs e)
        {

        }

        private async Task searchData(string type, string content)
        {
            // listView1.Items.Clear();
            using (var client = new HttpClient())
            {

                string url = $"http://207.154.230.96:3000/faturalar/searchdata?{type}={content}";
                var response = await client.GetStringAsync(url);
                var faturalar = JsonConvert.DeserializeObject<List<Faturalar>>(response);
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
                    // listView1.Items.Add(item);
                }



            }
        }

        private int fullEmpty()
        {
            if (!string.IsNullOrEmpty(txtId.Text) || !string.IsNullOrEmpty(txtTelefon.Text))
                return 1;
            return 0;
        }

        private async void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        private async void txtTelefon_TextChanged(object sender, EventArgs e)
        {
            if (aramaModu && txtTelefon.Text != "" && txtTelefon.Text != " ")
                await searchData("telefon", txtTelefon.Text);
            else if (aramaModu && fullEmpty() == 0)
                await getir();
        }

        private void materialFlatButton2_Click(object sender, EventArgs e)
        {

        }

        private void txtTelefon_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private async void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            /* ListViewItem secilen = listView1.SelectedItems[0];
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
             is_listview = false;*/
        }

        private async void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            duplicateTelkontrol = true;
            is_listview = true;
            güncellemeModu = true;
            cmb_isimler.Enabled = false;
            btnEG.Text = "Güncelle";
            Guna2DataGridView guna;
            guna = (Guna2DataGridView)sender;
            if (guna != null)
            {
                txtId.Text = guna.CurrentRow.Cells[0].Value.ToString();
                cmb_isimler.Text = guna.CurrentRow.Cells[1].Value.ToString();
                txtTelefon.Text = guna.CurrentRow.Cells[2].Value.ToString();
                txtFirma.Text = guna.CurrentRow.Cells[3].Value.ToString();
                txtOlusTarihi.Text = guna.CurrentRow.Cells[4].Value.ToString();
                txtTutar.Text = guna.CurrentRow.Cells[5].Value.ToString();
                richTextBox1.Text = guna.CurrentRow.Cells[6].Value.ToString();
                txtFaturaNo.Text = guna.CurrentRow.Cells[7].Value.ToString();
                txtKdvOrani.Text = guna.CurrentRow.Cells[8].Value.ToString();
                txtKdvTutari.Text = guna.CurrentRow.Cells[9].Value.ToString();
                txtToplamTutar.Text = (decimal.Parse(guna.CurrentRow.Cells[5].Value.ToString()) + decimal.Parse(guna.CurrentRow.Cells[9].Value.ToString())).ToString();
                dateTimePicker1.Text = guna.CurrentRow.Cells[10].Value.ToString();
                comboBox1.Text = guna.CurrentRow.Cells[11].Value.ToString();
                musteri_id = await musteri_id_getir($"http://207.154.230.96:3000/musteriler/byname/{guna.CurrentRow.Cells[2].Value.ToString()}");
                comboBox2.Text = await musteri_odeme_durumu_sorgula();
                duplicateTelkontrol = false;
                is_listview = false;

            }
        }

        private async void cmb_isimler_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (aramaModu && cmb_isimler.SelectedIndex > 0)
                await searchData("ad_soyad", comboBox1.SelectedItem.ToString());
            else if (aramaModu && cmb_isimler.SelectedIndex == 0)
                await getir();
            if (duplicateTelkontrol || is_listview)
                return;
            try
            {
                txtTelefon.Text = await musteri_tel_getir($"http://207.154.230.96:3000/musteriler/getphone/{cmb_isimler.SelectedItem.ToString()}?firma_id={Kullanici.Current.firma_id}");

            }
            catch (Exception)
            {

                return;
            }

            txtKdvOrani.Text = "20,00";
            if (string.IsNullOrEmpty(txtTelefon.Text))
            {
                txtTelefon.Text = "";
                return;
            }
            musteri_id = await musteri_id_getir($"http://207.154.230.96:3000/musteriler/byname/{txtTelefon.Text}");

            string no = await sonfatura($"http://207.154.230.96:3000/faturalar/getlast/{Kullanici.Current.firma_id}");

            txtFaturaNo.Text = $"{Kullanici.Current.firma_kodu}-{DateTime.Now.Year}-{no}";
        }

        private async void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            if (aramaModu)
            {
                MessageBox.Show("Arama modundayken ekleme/güncelleme işlemi yapılamaz.", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (güncellemeModu)
            {
                await güncelleme();
            }
            else
            {
                await ekleme();
            }
        }

        private async void guna2Button1_Click_1(object sender, EventArgs e)
        {
            if (aramaModu)
            {
                MessageBox.Show("Arama modundayken silme işlemi yapılamaz.", name, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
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

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if(cmbKategori.SelectedIndex == 0)
            {
                MessageBox.Show("Lütfen kategori seçin", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private async void txtId_TextChanged_1(object sender, EventArgs e)
        {
            if (aramaModu && txtId.Text != "" && txtId.Text != " ")
                await searchData("id", txtId.Text);
            else if (aramaModu && fullEmpty() == 0)
                await getir();
        }

        private void txtTutar_TextChanged_1(object sender, EventArgs e)
        {
            if (double.TryParse(txtTutar.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double tutar) && double.TryParse(txtKdvOrani.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double kdvorani))
            {
                double kdvTutar = tutar * kdvorani / 100.0;
                txtKdvTutari.Text = kdvTutar.ToString("F2", CultureInfo.CurrentCulture);
                txtToplamTutar.Text = (tutar + kdvTutar).ToString("F2", CultureInfo.CurrentCulture);
            }
            else
            {
                txtKdvTutari.Text = "0.00";
                txtToplamTutar.Text = "0.00";
            }
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKategori.SelectedIndex == 5)
            {
                MessageBox.Show("Henüz yapım aşamasında", "BEKA Yazılım", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbKategori.SelectedIndex = 0;
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
    
        }
    }
}

//readonly aktif olcak // oldu
//butonların işlevi yeni butonlara devredilecek // oldu
//formun farklı ekran boyutlarında düzgün gözükmesi sağlanacak

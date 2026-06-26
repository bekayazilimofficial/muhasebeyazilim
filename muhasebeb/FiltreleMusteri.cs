using MaterialSkin.Controls;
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
using System.Net;
using System.Net.Http;
using System.IO;
using System.Web.Configuration;
using System.Web.Script.Serialization;

namespace muhasebeb
{
    public partial class FiltreleMusteri : MaterialForm
    {
        string name;
        public FiltreleMusteri(string adSoyad)
        {
            name = adSoyad;
            InitializeComponent();
        }
        public string dtelefon { get; set; }
        private async Task getir()
        {
            listView1.Items.Clear();
            using (HttpClient client = new HttpClient())
            {
                string url = $"http://207.154.230.96:3000/musteriler/byid/{Kullanici.Current.firma_id}?ad_soyad={name}";
                var resp = await client.GetAsync(url);
                var musteriler = JsonConvert.DeserializeObject<List<Musterii>>(await resp.Content.ReadAsStringAsync());
                foreach (var m in musteriler)
                {
                    ListViewItem item = new ListViewItem(m.id.ToString());
                    item.SubItems.Add(m.ad_soyad.ToString());
                    item.SubItems.Add(m.telefon.ToString());
                    listView1.Items.Add(item);
                }

            }
        }
        private async void FiltreleMusteri_Load(object sender, EventArgs e)
        {
            await getir();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 0)
            {
                string telefon = listView1.SelectedItems[0].SubItems[2].Text;
                if (MessageBox.Show($"Bu numara ({telefon}) üzerinden işleme devam edilecektir onaylıyor musunuz?", "BEKA Yazılım", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    this.dtelefon = telefon;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}


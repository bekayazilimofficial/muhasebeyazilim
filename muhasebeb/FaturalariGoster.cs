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


namespace muhasebeb
{
    public partial class FaturalariGoster : MaterialForm
    {
        string firma_isim;
        public FaturalariGoster(string firmaisim)
        {
            firma_isim = firmaisim;
            InitializeComponent();
        }

        public string dfatura_no { get; set; }
        private void FaturalariGoster_Load(object sender, EventArgs e)
        {
            helper.StyleListView(listView1);
            using (var client = new HttpClient())
            {
                var url = $"http://207.154.230.96:3000/faturalar/{firma_isim}";
                var response = client.GetStringAsync(url).Result;
                var faturalar = JsonConvert.DeserializeObject<List<Faturalar>>(response);
                foreach (var fatura in faturalar)
                {
                    var listViewItem = new ListViewItem(fatura.id.ToString());
                    listViewItem.SubItems.Add(fatura.fatura_no);
                    listViewItem.SubItems.Add(fatura.aciklama);
                    listView1.Items.Add(listViewItem);
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            dfatura_no = listView1.SelectedItems[0].SubItems[1].Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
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
}




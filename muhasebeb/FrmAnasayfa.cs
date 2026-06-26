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
using MaterialSkin;
using System.Net.Http;
using Newtonsoft.Json;  
using System.Net;
using System.IO;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Threading;

namespace muhasebeb
{
    public partial class FrmAnasayfa : MaterialForm
    {
        public FrmAnasayfa()
        {
            InitializeComponent();
        }

        string[] btn_isimler = { "FATURALAR", "MÜŞTERİLER", "TAHSİLATLAR", "AYARLAR" };

        private void FrmAnasayfa_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < btn_isimler.Length; i++)
            {
                MaterialFlatButton btn = new MaterialFlatButton();
                btn.Tag = btn_isimler[i];
                btn.Text = btn_isimler[i];
                btn.Size = new Size(200, 100);
                btn.Margin = new Padding(10);
                btn.Click += Btn_Click;
                flowLayoutPanel1.Controls.Add(btn);         
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
           MaterialFlatButton btn = sender as MaterialFlatButton;
            if(btn.Tag.ToString() == "FATURALAR")
                {
                Form1 frmFaturalar = new Form1();
                frmFaturalar.ShowDialog();
            }
            else if (btn.Tag.ToString() == "MÜŞTERİLER")
            {
                MusteriEkle frmMusteriler = new MusteriEkle();
                frmMusteriler.ShowDialog();
            }
            else if ( btn.Tag.ToString() == "TAHSİLATLAR")
            {
                FrmTahsilatlar frmTahsilatlar = new FrmTahsilatlar();
                frmTahsilatlar.ShowDialog();
            }
        }
    }
}

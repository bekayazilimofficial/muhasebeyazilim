namespace muhasebeb
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.cID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cAdSoyad = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cTelefon = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cFirmaİsim = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cOlusTarihi = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cTutar = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cAciklama = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cFaturaNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cKdvOrani = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cKdvTutar = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cFatOdemeTarihi = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cOdemeDurumu = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lblMerhaba = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel5 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel6 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel7 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel8 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel9 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel10 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel11 = new MaterialSkin.Controls.MaterialLabel();
            this.txtId = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txtFirma = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txtOlusTarihi = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txtTutar = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txtFaturaNo = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txtKdvOrani = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txtKdvTutari = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.materialLabel12 = new MaterialSkin.Controls.MaterialLabel();
            this.txtToplamTutar = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnEG = new MaterialSkin.Controls.MaterialRaisedButton();
            this.btnSil = new MaterialSkin.Controls.MaterialRaisedButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtTelefon = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.materialLabel13 = new MaterialSkin.Controls.MaterialLabel();
            this.cmb_isimler = new System.Windows.Forms.ComboBox();
            this.materialLabel14 = new MaterialSkin.Controls.MaterialLabel();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.materialLabel15 = new MaterialSkin.Controls.MaterialLabel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.materialLabel16 = new MaterialSkin.Controls.MaterialLabel();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(261, 432);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Liste";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(363, 392);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cID,
            this.cAdSoyad,
            this.cTelefon,
            this.cFirmaİsim,
            this.cOlusTarihi,
            this.cTutar,
            this.cAciklama,
            this.cFaturaNo,
            this.cKdvOrani,
            this.cKdvTutar,
            this.cFatOdemeTarihi,
            this.cOdemeDurumu});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(39, 464);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(784, 225);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // cID
            // 
            this.cID.Text = "ID";
            // 
            // cAdSoyad
            // 
            this.cAdSoyad.Text = "AD SOYAD";
            // 
            // cTelefon
            // 
            this.cTelefon.Text = "TELEFON";
            // 
            // cFirmaİsim
            // 
            this.cFirmaİsim.Text = "FİRMA İSMİ";
            // 
            // cOlusTarihi
            // 
            this.cOlusTarihi.Text = "OLUŞTURULMA TARİHİ";
            this.cOlusTarihi.Width = 118;
            // 
            // cTutar
            // 
            this.cTutar.Text = "TUTAR";
            // 
            // cAciklama
            // 
            this.cAciklama.Text = "AÇIKLAMA";
            // 
            // cFaturaNo
            // 
            this.cFaturaNo.Text = "FATURA NO";
            // 
            // cKdvOrani
            // 
            this.cKdvOrani.Text = "KDV ORANI";
            // 
            // cKdvTutar
            // 
            this.cKdvTutar.Text = "KDV TUTARI";
            // 
            // cFatOdemeTarihi
            // 
            this.cFatOdemeTarihi.Text = "FATURA ÖDEME TARİHİ";
            // 
            // cOdemeDurumu
            // 
            this.cOdemeDurumu.Text = "ÖDEME DURUMU";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(314, 364);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(177, 22);
            this.textBox1.TabIndex = 3;
            // 
            // lblMerhaba
            // 
            this.lblMerhaba.AutoSize = true;
            this.lblMerhaba.Depth = 0;
            this.lblMerhaba.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblMerhaba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblMerhaba.Location = new System.Drawing.Point(35, 100);
            this.lblMerhaba.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMerhaba.Name = "lblMerhaba";
            this.lblMerhaba.Size = new System.Drawing.Size(136, 24);
            this.lblMerhaba.TabIndex = 4;
            this.lblMerhaba.Text = "materialLabel1";
            this.lblMerhaba.Click += new System.EventHandler(this.lblMerhaba_Click);
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel1.Location = new System.Drawing.Point(884, 126);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(37, 24);
            this.materialLabel1.TabIndex = 5;
            this.materialLabel1.Text = "ID :";
            // 
            // materialLabel2
            // 
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Depth = 0;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel2.Location = new System.Drawing.Point(884, 165);
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(108, 24);
            this.materialLabel2.TabIndex = 6;
            this.materialLabel2.Text = "AD SOYAD :";
            // 
            // materialLabel3
            // 
            this.materialLabel3.AutoSize = true;
            this.materialLabel3.Depth = 0;
            this.materialLabel3.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel3.Location = new System.Drawing.Point(884, 231);
            this.materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel3.Name = "materialLabel3";
            this.materialLabel3.Size = new System.Drawing.Size(120, 24);
            this.materialLabel3.TabIndex = 7;
            this.materialLabel3.Text = "FİRMA İSMİ :";
            // 
            // materialLabel4
            // 
            this.materialLabel4.AutoSize = true;
            this.materialLabel4.Depth = 0;
            this.materialLabel4.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel4.Location = new System.Drawing.Point(884, 269);
            this.materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel4.Name = "materialLabel4";
            this.materialLabel4.Size = new System.Drawing.Size(216, 24);
            this.materialLabel4.TabIndex = 8;
            this.materialLabel4.Text = "OLUŞTURULMA TARİHİ :";
            // 
            // materialLabel5
            // 
            this.materialLabel5.AutoSize = true;
            this.materialLabel5.Depth = 0;
            this.materialLabel5.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel5.Location = new System.Drawing.Point(884, 305);
            this.materialLabel5.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel5.Name = "materialLabel5";
            this.materialLabel5.Size = new System.Drawing.Size(78, 24);
            this.materialLabel5.TabIndex = 9;
            this.materialLabel5.Text = "TUTAR :";
            // 
            // materialLabel6
            // 
            this.materialLabel6.AutoSize = true;
            this.materialLabel6.Depth = 0;
            this.materialLabel6.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel6.Location = new System.Drawing.Point(884, 339);
            this.materialLabel6.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel6.Name = "materialLabel6";
            this.materialLabel6.Size = new System.Drawing.Size(112, 24);
            this.materialLabel6.TabIndex = 10;
            this.materialLabel6.Text = "AÇIKLAMA :";
            // 
            // materialLabel7
            // 
            this.materialLabel7.AutoSize = true;
            this.materialLabel7.Depth = 0;
            this.materialLabel7.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel7.Location = new System.Drawing.Point(884, 475);
            this.materialLabel7.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel7.Name = "materialLabel7";
            this.materialLabel7.Size = new System.Drawing.Size(122, 24);
            this.materialLabel7.TabIndex = 11;
            this.materialLabel7.Text = "FATURA NO :";
            // 
            // materialLabel8
            // 
            this.materialLabel8.AutoSize = true;
            this.materialLabel8.Depth = 0;
            this.materialLabel8.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel8.Location = new System.Drawing.Point(884, 509);
            this.materialLabel8.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel8.Name = "materialLabel8";
            this.materialLabel8.Size = new System.Drawing.Size(117, 24);
            this.materialLabel8.TabIndex = 12;
            this.materialLabel8.Text = "KDV ORANI :";
            // 
            // materialLabel9
            // 
            this.materialLabel9.AutoSize = true;
            this.materialLabel9.Depth = 0;
            this.materialLabel9.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel9.Location = new System.Drawing.Point(884, 546);
            this.materialLabel9.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel9.Name = "materialLabel9";
            this.materialLabel9.Size = new System.Drawing.Size(124, 24);
            this.materialLabel9.TabIndex = 13;
            this.materialLabel9.Text = "KDV TUTARI :";
            // 
            // materialLabel10
            // 
            this.materialLabel10.AutoSize = true;
            this.materialLabel10.Depth = 0;
            this.materialLabel10.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel10.Location = new System.Drawing.Point(884, 615);
            this.materialLabel10.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel10.Name = "materialLabel10";
            this.materialLabel10.Size = new System.Drawing.Size(223, 24);
            this.materialLabel10.TabIndex = 14;
            this.materialLabel10.Text = "FATURA ÖDEME TARİHİ :";
            // 
            // materialLabel11
            // 
            this.materialLabel11.AutoSize = true;
            this.materialLabel11.Depth = 0;
            this.materialLabel11.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel11.Location = new System.Drawing.Point(884, 648);
            this.materialLabel11.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel11.Name = "materialLabel11";
            this.materialLabel11.Size = new System.Drawing.Size(166, 24);
            this.materialLabel11.TabIndex = 15;
            this.materialLabel11.Text = "ÖDEME DURUMU :";
            // 
            // txtId
            // 
            this.txtId.Depth = 0;
            this.txtId.Enabled = false;
            this.txtId.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtId.Hint = "";
            this.txtId.Location = new System.Drawing.Point(1028, 126);
            this.txtId.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtId.Name = "txtId";
            this.txtId.PasswordChar = '\0';
            this.txtId.SelectedText = "";
            this.txtId.SelectionLength = 0;
            this.txtId.SelectionStart = 0;
            this.txtId.Size = new System.Drawing.Size(114, 28);
            this.txtId.TabIndex = 16;
            this.txtId.UseSystemPasswordChar = false;
            // 
            // txtFirma
            // 
            this.txtFirma.Depth = 0;
            this.txtFirma.Enabled = false;
            this.txtFirma.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtFirma.Hint = "";
            this.txtFirma.Location = new System.Drawing.Point(1072, 231);
            this.txtFirma.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtFirma.Name = "txtFirma";
            this.txtFirma.PasswordChar = '\0';
            this.txtFirma.SelectedText = "";
            this.txtFirma.SelectionLength = 0;
            this.txtFirma.SelectionStart = 0;
            this.txtFirma.Size = new System.Drawing.Size(243, 28);
            this.txtFirma.TabIndex = 18;
            this.txtFirma.UseSystemPasswordChar = false;
            // 
            // txtOlusTarihi
            // 
            this.txtOlusTarihi.Depth = 0;
            this.txtOlusTarihi.Enabled = false;
            this.txtOlusTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOlusTarihi.Hint = "";
            this.txtOlusTarihi.Location = new System.Drawing.Point(1126, 269);
            this.txtOlusTarihi.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtOlusTarihi.Name = "txtOlusTarihi";
            this.txtOlusTarihi.PasswordChar = '\0';
            this.txtOlusTarihi.SelectedText = "";
            this.txtOlusTarihi.SelectionLength = 0;
            this.txtOlusTarihi.SelectionStart = 0;
            this.txtOlusTarihi.Size = new System.Drawing.Size(243, 28);
            this.txtOlusTarihi.TabIndex = 19;
            this.txtOlusTarihi.UseSystemPasswordChar = false;
            // 
            // txtTutar
            // 
            this.txtTutar.Depth = 0;
            this.txtTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTutar.Hint = "";
            this.txtTutar.Location = new System.Drawing.Point(989, 305);
            this.txtTutar.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.PasswordChar = '\0';
            this.txtTutar.SelectedText = "";
            this.txtTutar.SelectionLength = 0;
            this.txtTutar.SelectionStart = 0;
            this.txtTutar.Size = new System.Drawing.Size(243, 28);
            this.txtTutar.TabIndex = 20;
            this.txtTutar.UseSystemPasswordChar = false;
            this.txtTutar.Click += new System.EventHandler(this.txtTutar_Click);
            this.txtTutar.TextChanged += new System.EventHandler(this.txtTutar_TextChanged);
            // 
            // txtFaturaNo
            // 
            this.txtFaturaNo.Depth = 0;
            this.txtFaturaNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtFaturaNo.Hint = "";
            this.txtFaturaNo.Location = new System.Drawing.Point(1028, 475);
            this.txtFaturaNo.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtFaturaNo.Name = "txtFaturaNo";
            this.txtFaturaNo.PasswordChar = '\0';
            this.txtFaturaNo.SelectedText = "";
            this.txtFaturaNo.SelectionLength = 0;
            this.txtFaturaNo.SelectionStart = 0;
            this.txtFaturaNo.Size = new System.Drawing.Size(243, 28);
            this.txtFaturaNo.TabIndex = 22;
            this.txtFaturaNo.UseSystemPasswordChar = false;
            // 
            // txtKdvOrani
            // 
            this.txtKdvOrani.Depth = 0;
            this.txtKdvOrani.Enabled = false;
            this.txtKdvOrani.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKdvOrani.Hint = "";
            this.txtKdvOrani.Location = new System.Drawing.Point(1028, 509);
            this.txtKdvOrani.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtKdvOrani.Name = "txtKdvOrani";
            this.txtKdvOrani.PasswordChar = '\0';
            this.txtKdvOrani.SelectedText = "";
            this.txtKdvOrani.SelectionLength = 0;
            this.txtKdvOrani.SelectionStart = 0;
            this.txtKdvOrani.Size = new System.Drawing.Size(243, 28);
            this.txtKdvOrani.TabIndex = 23;
            this.txtKdvOrani.UseSystemPasswordChar = false;
            // 
            // txtKdvTutari
            // 
            this.txtKdvTutari.Depth = 0;
            this.txtKdvTutari.Enabled = false;
            this.txtKdvTutari.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKdvTutari.Hint = "";
            this.txtKdvTutari.Location = new System.Drawing.Point(1028, 546);
            this.txtKdvTutari.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtKdvTutari.Name = "txtKdvTutari";
            this.txtKdvTutari.PasswordChar = '\0';
            this.txtKdvTutari.SelectedText = "";
            this.txtKdvTutari.SelectionLength = 0;
            this.txtKdvTutari.SelectionStart = 0;
            this.txtKdvTutari.Size = new System.Drawing.Size(243, 28);
            this.txtKdvTutari.TabIndex = 24;
            this.txtKdvTutari.UseSystemPasswordChar = false;
            // 
            // materialLabel12
            // 
            this.materialLabel12.AutoSize = true;
            this.materialLabel12.Depth = 0;
            this.materialLabel12.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel12.Location = new System.Drawing.Point(884, 581);
            this.materialLabel12.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel12.Name = "materialLabel12";
            this.materialLabel12.Size = new System.Drawing.Size(158, 24);
            this.materialLabel12.TabIndex = 27;
            this.materialLabel12.Text = "TOPLAM TUTAR :";
            // 
            // txtToplamTutar
            // 
            this.txtToplamTutar.Depth = 0;
            this.txtToplamTutar.Enabled = false;
            this.txtToplamTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtToplamTutar.Hint = "";
            this.txtToplamTutar.Location = new System.Drawing.Point(1103, 581);
            this.txtToplamTutar.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtToplamTutar.Name = "txtToplamTutar";
            this.txtToplamTutar.PasswordChar = '\0';
            this.txtToplamTutar.SelectedText = "";
            this.txtToplamTutar.SelectionLength = 0;
            this.txtToplamTutar.SelectionStart = 0;
            this.txtToplamTutar.Size = new System.Drawing.Size(243, 28);
            this.txtToplamTutar.TabIndex = 28;
            this.txtToplamTutar.UseSystemPasswordChar = false;
            // 
            // richTextBox1
            // 
            this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.richTextBox1.Location = new System.Drawing.Point(1028, 339);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(524, 130);
            this.richTextBox1.TabIndex = 29;
            this.richTextBox1.Text = "";
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // btnEG
            // 
            this.btnEG.Depth = 0;
            this.btnEG.Location = new System.Drawing.Point(1081, 698);
            this.btnEG.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEG.Name = "btnEG";
            this.btnEG.Primary = true;
            this.btnEG.Size = new System.Drawing.Size(124, 44);
            this.btnEG.TabIndex = 30;
            this.btnEG.Text = "X";
            this.btnEG.UseVisualStyleBackColor = true;
            this.btnEG.Click += new System.EventHandler(this.btnEG_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSil.Depth = 0;
            this.btnSil.Location = new System.Drawing.Point(1222, 698);
            this.btnSil.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSil.Name = "btnSil";
            this.btnSil.Primary = true;
            this.btnSil.Size = new System.Drawing.Size(124, 44);
            this.btnSil.TabIndex = 31;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Location = new System.Drawing.Point(1163, 121);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 33);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            this.pictureBox1.DoubleClick += new System.EventHandler(this.pictureBox1_DoubleClick);
            // 
            // txtTelefon
            // 
            this.txtTelefon.Depth = 0;
            this.txtTelefon.Enabled = false;
            this.txtTelefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTelefon.Hint = "";
            this.txtTelefon.Location = new System.Drawing.Point(1039, 198);
            this.txtTelefon.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.PasswordChar = '\0';
            this.txtTelefon.SelectedText = "";
            this.txtTelefon.SelectionLength = 0;
            this.txtTelefon.SelectionStart = 0;
            this.txtTelefon.Size = new System.Drawing.Size(243, 28);
            this.txtTelefon.TabIndex = 34;
            this.txtTelefon.UseSystemPasswordChar = false;
            // 
            // materialLabel13
            // 
            this.materialLabel13.AutoSize = true;
            this.materialLabel13.Depth = 0;
            this.materialLabel13.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel13.Location = new System.Drawing.Point(884, 198);
            this.materialLabel13.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel13.Name = "materialLabel13";
            this.materialLabel13.Size = new System.Drawing.Size(101, 24);
            this.materialLabel13.TabIndex = 33;
            this.materialLabel13.Text = "TELEFON :";
            // 
            // cmb_isimler
            // 
            this.cmb_isimler.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_isimler.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmb_isimler.FormattingEnabled = true;
            this.cmb_isimler.Location = new System.Drawing.Point(1019, 159);
            this.cmb_isimler.Name = "cmb_isimler";
            this.cmb_isimler.Size = new System.Drawing.Size(204, 33);
            this.cmb_isimler.TabIndex = 35;
            this.cmb_isimler.SelectedIndexChanged += new System.EventHandler(this.cmb_isimler_SelectedIndexChanged);
            // 
            // materialLabel14
            // 
            this.materialLabel14.AutoSize = true;
            this.materialLabel14.Depth = 0;
            this.materialLabel14.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel14.Location = new System.Drawing.Point(1251, 165);
            this.materialLabel14.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel14.Name = "materialLabel14";
            this.materialLabel14.Size = new System.Drawing.Size(0, 24);
            this.materialLabel14.TabIndex = 36;
            // 
            // toolTip1
            // 
            this.toolTip1.IsBalloon = true;
            // 
            // materialLabel15
            // 
            this.materialLabel15.AutoSize = true;
            this.materialLabel15.Depth = 0;
            this.materialLabel15.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel15.Location = new System.Drawing.Point(1238, 165);
            this.materialLabel15.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel15.Name = "materialLabel15";
            this.materialLabel15.Size = new System.Drawing.Size(19, 24);
            this.materialLabel15.TabIndex = 37;
            this.materialLabel15.Text = "?";
            this.toolTip1.SetToolTip(this.materialLabel15, "Buradaki isim listesi firmanıza bağlı müşterileri gösterir. Yeni bir müşteri için" +
        " fatura kesmek istiyorsanız öncelikle müşteriyi eklemeniz gerekir");
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Location = new System.Drawing.Point(1218, 121);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(33, 33);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 40;
            this.pictureBox2.TabStop = false;
            this.toolTip1.SetToolTip(this.pictureBox2, "Formu tamamen temizler");
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // materialLabel16
            // 
            this.materialLabel16.AutoSize = true;
            this.materialLabel16.Cursor = System.Windows.Forms.Cursors.Hand;
            this.materialLabel16.Depth = 0;
            this.materialLabel16.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel16.Location = new System.Drawing.Point(1263, 168);
            this.materialLabel16.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel16.Name = "materialLabel16";
            this.materialLabel16.Size = new System.Drawing.Size(114, 24);
            this.materialLabel16.TabIndex = 38;
            this.materialLabel16.Text = "Müşteri ekle";
            this.materialLabel16.Click += new System.EventHandler(this.materialLabel16_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(1126, 615);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(266, 26);
            this.dateTimePicker1.TabIndex = 39;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Beklemede",
            "Ödendi"});
            this.comboBox1.Location = new System.Drawing.Point(1081, 648);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(204, 33);
            this.comboBox1.TabIndex = 41;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // comboBox2
            // 
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "Ödeme Yöntemi Seçin",
            "Havale",
            "Nakit",
            "Kredi Kartı"});
            this.comboBox2.Location = new System.Drawing.Point(1301, 648);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(251, 33);
            this.comboBox2.TabIndex = 42;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(1652, 811);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.materialLabel16);
            this.Controls.Add(this.materialLabel15);
            this.Controls.Add(this.materialLabel14);
            this.Controls.Add(this.cmb_isimler);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.materialLabel13);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnEG);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.txtToplamTutar);
            this.Controls.Add(this.materialLabel12);
            this.Controls.Add(this.txtKdvTutari);
            this.Controls.Add(this.txtKdvOrani);
            this.Controls.Add(this.txtFaturaNo);
            this.Controls.Add(this.txtTutar);
            this.Controls.Add(this.txtOlusTarihi);
            this.Controls.Add(this.txtFirma);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.materialLabel11);
            this.Controls.Add(this.materialLabel10);
            this.Controls.Add(this.materialLabel9);
            this.Controls.Add(this.materialLabel8);
            this.Controls.Add(this.materialLabel7);
            this.Controls.Add(this.materialLabel6);
            this.Controls.Add(this.materialLabel5);
            this.Controls.Add(this.materialLabel4);
            this.Controls.Add(this.materialLabel3);
            this.Controls.Add(this.materialLabel2);
            this.Controls.Add(this.materialLabel1);
            this.Controls.Add(this.lblMerhaba);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader cID;
        private System.Windows.Forms.ColumnHeader cAdSoyad;
        private System.Windows.Forms.ColumnHeader cFirmaİsim;
        private System.Windows.Forms.ColumnHeader cTutar;
        private System.Windows.Forms.ColumnHeader cAciklama;
        private System.Windows.Forms.ColumnHeader cFaturaNo;
        private System.Windows.Forms.ColumnHeader cOlusTarihi;
        private System.Windows.Forms.TextBox textBox1;
        private MaterialSkin.Controls.MaterialLabel lblMerhaba;
        private System.Windows.Forms.ColumnHeader cKdvOrani;
        private System.Windows.Forms.ColumnHeader cKdvTutar;
        private System.Windows.Forms.ColumnHeader cFatOdemeTarihi;
        private System.Windows.Forms.ColumnHeader cOdemeDurumu;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private MaterialSkin.Controls.MaterialLabel materialLabel5;
        private MaterialSkin.Controls.MaterialLabel materialLabel6;
        private MaterialSkin.Controls.MaterialLabel materialLabel7;
        private MaterialSkin.Controls.MaterialLabel materialLabel8;
        private MaterialSkin.Controls.MaterialLabel materialLabel9;
        private MaterialSkin.Controls.MaterialLabel materialLabel10;
        private MaterialSkin.Controls.MaterialLabel materialLabel11;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtId;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtFirma;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtOlusTarihi;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtTutar;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtFaturaNo;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtKdvOrani;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtKdvTutari;
        private MaterialSkin.Controls.MaterialLabel materialLabel12;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtToplamTutar;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private MaterialSkin.Controls.MaterialRaisedButton btnEG;
        private MaterialSkin.Controls.MaterialRaisedButton btnSil;
        private System.Windows.Forms.PictureBox pictureBox1;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtTelefon;
        private MaterialSkin.Controls.MaterialLabel materialLabel13;
        private System.Windows.Forms.ColumnHeader cTelefon;
        private System.Windows.Forms.ComboBox cmb_isimler;
        private MaterialSkin.Controls.MaterialLabel materialLabel14;
        private System.Windows.Forms.ToolTip toolTip1;
        private MaterialSkin.Controls.MaterialLabel materialLabel15;
        private MaterialSkin.Controls.MaterialLabel materialLabel16;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
    }
}


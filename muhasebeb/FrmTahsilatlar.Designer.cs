namespace muhasebeb
{
    partial class FrmTahsilatlar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listView1 = new System.Windows.Forms.ListView();
            this.cID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Firmaİsim = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.FATURANO = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ÖDEMETARİHİ = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ÖDEMETUTARI = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ÖDEMEYÖNTMİ = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cAciklama = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtid = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel5 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel6 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel7 = new MaterialSkin.Controls.MaterialLabel();
            this.txtfirmaisim = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txtfaturano = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txtodemetutari = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnSil = new MaterialSkin.Controls.MaterialRaisedButton();
            this.btnEG = new MaterialSkin.Controls.MaterialRaisedButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.materialLabel8 = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cID,
            this.Firmaİsim,
            this.FATURANO,
            this.ÖDEMETARİHİ,
            this.ÖDEMETUTARI,
            this.ÖDEMEYÖNTMİ,
            this.cAciklama});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 109);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(815, 563);
            this.listView1.TabIndex = 3;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.listView1.Click += new System.EventHandler(this.listView1_Click);
            this.listView1.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            // 
            // cID
            // 
            this.cID.Text = "ID";
            this.cID.Width = 100;
            // 
            // Firmaİsim
            // 
            this.Firmaİsim.Text = "FİRMA İSMİ";
            this.Firmaİsim.Width = 100;
            // 
            // FATURANO
            // 
            this.FATURANO.Text = "FATURA NO";
            this.FATURANO.Width = 100;
            // 
            // ÖDEMETARİHİ
            // 
            this.ÖDEMETARİHİ.Text = "ÖDEME TARİHİ";
            this.ÖDEMETARİHİ.Width = 100;
            // 
            // ÖDEMETUTARI
            // 
            this.ÖDEMETUTARI.Text = "ÖDEME TUTARI";
            this.ÖDEMETUTARI.Width = 100;
            // 
            // ÖDEMEYÖNTMİ
            // 
            this.ÖDEMEYÖNTMİ.Text = "ÖDEME YÖNTEMİ";
            // 
            // cAciklama
            // 
            this.cAciklama.Text = "AÇIKLAMA";
            this.cAciklama.Width = 100;
            // 
            // txtid
            // 
            this.txtid.Depth = 0;
            this.txtid.Enabled = false;
            this.txtid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtid.Hint = "";
            this.txtid.Location = new System.Drawing.Point(1073, 132);
            this.txtid.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtid.Name = "txtid";
            this.txtid.PasswordChar = '\0';
            this.txtid.SelectedText = "";
            this.txtid.SelectionLength = 0;
            this.txtid.SelectionStart = 0;
            this.txtid.Size = new System.Drawing.Size(70, 28);
            this.txtid.TabIndex = 4;
            this.txtid.UseSystemPasswordChar = false;
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel1.Location = new System.Drawing.Point(897, 132);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(32, 24);
            this.materialLabel1.TabIndex = 5;
            this.materialLabel1.Text = "ID:";
            // 
            // materialLabel2
            // 
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Depth = 0;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel2.Location = new System.Drawing.Point(897, 170);
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(115, 24);
            this.materialLabel2.TabIndex = 6;
            this.materialLabel2.Text = "FİRMA İSMİ:";
            // 
            // materialLabel3
            // 
            this.materialLabel3.AutoSize = true;
            this.materialLabel3.Depth = 0;
            this.materialLabel3.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel3.Location = new System.Drawing.Point(897, 206);
            this.materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel3.Name = "materialLabel3";
            this.materialLabel3.Size = new System.Drawing.Size(117, 24);
            this.materialLabel3.TabIndex = 7;
            this.materialLabel3.Text = "FATURA NO:";
            // 
            // materialLabel4
            // 
            this.materialLabel4.AutoSize = true;
            this.materialLabel4.Depth = 0;
            this.materialLabel4.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel4.Location = new System.Drawing.Point(897, 242);
            this.materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel4.Name = "materialLabel4";
            this.materialLabel4.Size = new System.Drawing.Size(143, 24);
            this.materialLabel4.TabIndex = 8;
            this.materialLabel4.Text = "ÖDEME TARİHİ:";
            // 
            // materialLabel5
            // 
            this.materialLabel5.AutoSize = true;
            this.materialLabel5.Depth = 0;
            this.materialLabel5.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel5.Location = new System.Drawing.Point(897, 277);
            this.materialLabel5.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel5.Name = "materialLabel5";
            this.materialLabel5.Size = new System.Drawing.Size(147, 24);
            this.materialLabel5.TabIndex = 9;
            this.materialLabel5.Text = "ÖDEME TUTARI:";
            // 
            // materialLabel6
            // 
            this.materialLabel6.AutoSize = true;
            this.materialLabel6.Depth = 0;
            this.materialLabel6.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel6.Location = new System.Drawing.Point(897, 317);
            this.materialLabel6.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel6.Name = "materialLabel6";
            this.materialLabel6.Size = new System.Drawing.Size(166, 24);
            this.materialLabel6.TabIndex = 10;
            this.materialLabel6.Text = "ÖDEME YÖNTEMİ:";
            // 
            // materialLabel7
            // 
            this.materialLabel7.AutoSize = true;
            this.materialLabel7.Depth = 0;
            this.materialLabel7.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel7.Location = new System.Drawing.Point(897, 356);
            this.materialLabel7.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel7.Name = "materialLabel7";
            this.materialLabel7.Size = new System.Drawing.Size(107, 24);
            this.materialLabel7.TabIndex = 11;
            this.materialLabel7.Text = "AÇIKLAMA:";
            // 
            // txtfirmaisim
            // 
            this.txtfirmaisim.Depth = 0;
            this.txtfirmaisim.Enabled = false;
            this.txtfirmaisim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtfirmaisim.Hint = "";
            this.txtfirmaisim.Location = new System.Drawing.Point(1073, 170);
            this.txtfirmaisim.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtfirmaisim.Name = "txtfirmaisim";
            this.txtfirmaisim.PasswordChar = '\0';
            this.txtfirmaisim.SelectedText = "";
            this.txtfirmaisim.SelectionLength = 0;
            this.txtfirmaisim.SelectionStart = 0;
            this.txtfirmaisim.Size = new System.Drawing.Size(267, 28);
            this.txtfirmaisim.TabIndex = 12;
            this.txtfirmaisim.UseSystemPasswordChar = false;
            // 
            // txtfaturano
            // 
            this.txtfaturano.Depth = 0;
            this.txtfaturano.Enabled = false;
            this.txtfaturano.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtfaturano.Hint = "";
            this.txtfaturano.Location = new System.Drawing.Point(1073, 206);
            this.txtfaturano.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtfaturano.Name = "txtfaturano";
            this.txtfaturano.PasswordChar = '\0';
            this.txtfaturano.SelectedText = "";
            this.txtfaturano.SelectionLength = 0;
            this.txtfaturano.SelectionStart = 0;
            this.txtfaturano.Size = new System.Drawing.Size(267, 28);
            this.txtfaturano.TabIndex = 13;
            this.txtfaturano.UseSystemPasswordChar = false;
            // 
            // txtodemetutari
            // 
            this.txtodemetutari.Depth = 0;
            this.txtodemetutari.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtodemetutari.Hint = "";
            this.txtodemetutari.Location = new System.Drawing.Point(1073, 277);
            this.txtodemetutari.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtodemetutari.Name = "txtodemetutari";
            this.txtodemetutari.PasswordChar = '\0';
            this.txtodemetutari.SelectedText = "";
            this.txtodemetutari.SelectionLength = 0;
            this.txtodemetutari.SelectionStart = 0;
            this.txtodemetutari.Size = new System.Drawing.Size(267, 28);
            this.txtodemetutari.TabIndex = 15;
            this.txtodemetutari.UseSystemPasswordChar = false;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.richTextBox1.Location = new System.Drawing.Point(1066, 358);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(501, 152);
            this.richTextBox1.TabIndex = 17;
            this.richTextBox1.Text = "";
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSil.Depth = 0;
            this.btnSil.Location = new System.Drawing.Point(1288, 516);
            this.btnSil.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSil.Name = "btnSil";
            this.btnSil.Primary = true;
            this.btnSil.Size = new System.Drawing.Size(124, 44);
            this.btnSil.TabIndex = 33;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnEG
            // 
            this.btnEG.Depth = 0;
            this.btnEG.Location = new System.Drawing.Point(1100, 516);
            this.btnEG.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEG.Name = "btnEG";
            this.btnEG.Primary = true;
            this.btnEG.Size = new System.Drawing.Size(167, 44);
            this.btnEG.TabIndex = 32;
            this.btnEG.Text = "X";
            this.btnEG.UseVisualStyleBackColor = true;
            this.btnEG.Click += new System.EventHandler(this.btnEG_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Location = new System.Drawing.Point(1221, 128);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(33, 33);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 42;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Location = new System.Drawing.Point(1166, 128);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 33);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 41;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Kredi Kartı",
            "Havale",
            "Nakit"});
            this.comboBox1.Location = new System.Drawing.Point(1073, 312);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(267, 33);
            this.comboBox1.TabIndex = 43;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePicker1.Location = new System.Drawing.Point(1073, 240);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(267, 26);
            this.dateTimePicker1.TabIndex = 44;
            // 
            // materialLabel8
            // 
            this.materialLabel8.AutoSize = true;
            this.materialLabel8.Depth = 0;
            this.materialLabel8.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel8.Location = new System.Drawing.Point(1346, 206);
            this.materialLabel8.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel8.Name = "materialLabel8";
            this.materialLabel8.Size = new System.Drawing.Size(72, 24);
            this.materialLabel8.TabIndex = 45;
            this.materialLabel8.Text = "Detay...";
            this.materialLabel8.Click += new System.EventHandler(this.materialLabel8_Click);
            // 
            // FrmTahsilatlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1605, 739);
            this.Controls.Add(this.materialLabel8);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnEG);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.txtodemetutari);
            this.Controls.Add(this.txtfaturano);
            this.Controls.Add(this.txtfirmaisim);
            this.Controls.Add(this.materialLabel7);
            this.Controls.Add(this.materialLabel6);
            this.Controls.Add(this.materialLabel5);
            this.Controls.Add(this.materialLabel4);
            this.Controls.Add(this.materialLabel3);
            this.Controls.Add(this.materialLabel2);
            this.Controls.Add(this.materialLabel1);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.listView1);
            this.Name = "FrmTahsilatlar";
            this.Text = "FrmTahsilatlar";
            this.Load += new System.EventHandler(this.FrmTahsilatlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader cID;
        private System.Windows.Forms.ColumnHeader Firmaİsim;
        private System.Windows.Forms.ColumnHeader FATURANO;
        private System.Windows.Forms.ColumnHeader ÖDEMETARİHİ;
        private System.Windows.Forms.ColumnHeader ÖDEMETUTARI;
        private System.Windows.Forms.ColumnHeader cAciklama;
        private System.Windows.Forms.ColumnHeader ÖDEMEYÖNTMİ;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtid;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private MaterialSkin.Controls.MaterialLabel materialLabel5;
        private MaterialSkin.Controls.MaterialLabel materialLabel6;
        private MaterialSkin.Controls.MaterialLabel materialLabel7;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtfirmaisim;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtfaturano;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtodemetutari;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private MaterialSkin.Controls.MaterialRaisedButton btnSil;
        private MaterialSkin.Controls.MaterialRaisedButton btnEG;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private MaterialSkin.Controls.MaterialLabel materialLabel8;
    }
}
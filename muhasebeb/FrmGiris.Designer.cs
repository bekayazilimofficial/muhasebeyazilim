namespace muhasebeb
{
    partial class FrmGiris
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
            this.txt_k_adi = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.txt_sifre = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.materialFlatButton1 = new MaterialSkin.Controls.MaterialFlatButton();
            this.SuspendLayout();
            // 
            // txt_k_adi
            // 
            this.txt_k_adi.Depth = 0;
            this.txt_k_adi.Hint = "";
            this.txt_k_adi.Location = new System.Drawing.Point(222, 143);
            this.txt_k_adi.MouseState = MaterialSkin.MouseState.HOVER;
            this.txt_k_adi.Name = "txt_k_adi";
            this.txt_k_adi.PasswordChar = '\0';
            this.txt_k_adi.SelectedText = "";
            this.txt_k_adi.SelectionLength = 0;
            this.txt_k_adi.SelectionStart = 0;
            this.txt_k_adi.Size = new System.Drawing.Size(262, 28);
            this.txt_k_adi.TabIndex = 0;
            this.txt_k_adi.UseSystemPasswordChar = false;
            // 
            // txt_sifre
            // 
            this.txt_sifre.Depth = 0;
            this.txt_sifre.Hint = "";
            this.txt_sifre.Location = new System.Drawing.Point(222, 201);
            this.txt_sifre.MouseState = MaterialSkin.MouseState.HOVER;
            this.txt_sifre.Name = "txt_sifre";
            this.txt_sifre.PasswordChar = '\0';
            this.txt_sifre.SelectedText = "";
            this.txt_sifre.SelectionLength = 0;
            this.txt_sifre.SelectionStart = 0;
            this.txt_sifre.Size = new System.Drawing.Size(262, 28);
            this.txt_sifre.TabIndex = 2;
            this.txt_sifre.UseSystemPasswordChar = false;
            // 
            // materialFlatButton1
            // 
            this.materialFlatButton1.AutoSize = true;
            this.materialFlatButton1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialFlatButton1.Depth = 0;
            this.materialFlatButton1.Location = new System.Drawing.Point(298, 238);
            this.materialFlatButton1.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialFlatButton1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialFlatButton1.Name = "materialFlatButton1";
            this.materialFlatButton1.Primary = false;
            this.materialFlatButton1.Size = new System.Drawing.Size(93, 36);
            this.materialFlatButton1.TabIndex = 3;
            this.materialFlatButton1.Text = "Giriş Yap";
            this.materialFlatButton1.UseVisualStyleBackColor = true;
            this.materialFlatButton1.Click += new System.EventHandler(this.materialFlatButton1_Click);
            // 
            // FrmGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(705, 360);
            this.Controls.Add(this.materialFlatButton1);
            this.Controls.Add(this.txt_sifre);
            this.Controls.Add(this.txt_k_adi);
            this.Name = "FrmGiris";
            this.Text = "Giriş Paneli";
            this.Load += new System.EventHandler(this.FrmGiris_Load);
            this.Shown += new System.EventHandler(this.FrmGiris_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialSingleLineTextField txt_k_adi;
        private MaterialSkin.Controls.MaterialSingleLineTextField txt_sifre;
        private MaterialSkin.Controls.MaterialFlatButton materialFlatButton1;
    }
}
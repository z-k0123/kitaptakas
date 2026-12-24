namespace kitaptakas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            uyeol = new Button();
            cikisyap = new Button();
            admingirisi = new Button();
            kullanicigrisi = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            kutuphane_groupbox = new GroupBox();
            kutuphane_tablo = new DataGridView();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            eslesenkullanicilar = new GroupBox();
            dataGridView3 = new DataGridView();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            contextMenuStrip1 = new ContextMenuStrip(components);
            takasonayla = new Button();
            istiyorum = new Button();
            takasaac = new Button();
            durumkaldir = new Button();
            duzenle = new Button();
            kitapsil = new Button();
            kitapekle_groupbox = new GroupBox();
            admin_kitapekle_kaydet = new Button();
            admin_yazar_gir = new TextBox();
            admin_kitapadı_gir = new TextBox();
            label3 = new Label();
            label4 = new Label();
            kullanicilar_groupbox = new GroupBox();
            kullanicilar_tablo = new DataGridView();
            Kullanicilar = new DataGridViewTextBoxColumn();
            kullanicisil = new Button();
            groupBox1.SuspendLayout();
            kutuphane_groupbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kutuphane_tablo).BeginInit();
            eslesenkullanicilar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            kitapekle_groupbox.SuspendLayout();
            kullanicilar_groupbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kullanicilar_tablo).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(uyeol);
            groupBox1.Controls.Add(cikisyap);
            groupBox1.Controls.Add(admingirisi);
            groupBox1.Controls.Add(kullanicigrisi);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(65, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(320, 198);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Giriş";
            // 
            // uyeol
            // 
            uyeol.Location = new Point(43, 116);
            uyeol.Name = "uyeol";
            uyeol.Size = new Size(119, 29);
            uyeol.TabIndex = 6;
            uyeol.Text = "Üye Ol";
            uyeol.UseVisualStyleBackColor = true;
            uyeol.Click += uyeol_Click;
            // 
            // cikisyap
            // 
            cikisyap.Location = new Point(45, 151);
            cikisyap.Name = "cikisyap";
            cikisyap.Size = new Size(117, 29);
            cikisyap.TabIndex = 7;
            cikisyap.Text = "Çıkış Yap";
            cikisyap.UseVisualStyleBackColor = true;
            cikisyap.Visible = false;
            cikisyap.Click += button1_Click_1;
            // 
            // admingirisi
            // 
            admingirisi.Location = new Point(168, 151);
            admingirisi.Name = "admingirisi";
            admingirisi.Size = new Size(119, 29);
            admingirisi.TabIndex = 5;
            admingirisi.Text = "Admin Girişi";
            admingirisi.UseVisualStyleBackColor = true;
            admingirisi.Click += admingirisi_Click;
            // 
            // kullanicigrisi
            // 
            kullanicigrisi.Location = new Point(168, 116);
            kullanicigrisi.Name = "kullanicigrisi";
            kullanicigrisi.Size = new Size(119, 29);
            kullanicigrisi.TabIndex = 4;
            kullanicigrisi.Text = "Kullanıcı girişi";
            kullanicigrisi.UseVisualStyleBackColor = true;
            kullanicigrisi.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(109, 71);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 3;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(109, 34);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 71);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 1;
            label2.Text = "Şifre";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 37);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı";
            // 
            // kutuphane_groupbox
            // 
            kutuphane_groupbox.Controls.Add(kutuphane_tablo);
            kutuphane_groupbox.Location = new Point(477, 12);
            kutuphane_groupbox.Name = "kutuphane_groupbox";
            kutuphane_groupbox.Size = new Size(499, 371);
            kutuphane_groupbox.TabIndex = 2;
            kutuphane_groupbox.TabStop = false;
            kutuphane_groupbox.Text = "Kütüphane";
            kutuphane_groupbox.Enter += kutuphane_groupbox_Enter;
            // 
            // kutuphane_tablo
            // 
            kutuphane_tablo.BackgroundColor = SystemColors.ControlLightLight;
            kutuphane_tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kutuphane_tablo.Columns.AddRange(new DataGridViewColumn[] { Column4, Column5, Column7 });
            kutuphane_tablo.Location = new Point(0, 26);
            kutuphane_tablo.Name = "kutuphane_tablo";
            kutuphane_tablo.RowHeadersWidth = 51;
            kutuphane_tablo.Size = new Size(493, 339);
            kutuphane_tablo.TabIndex = 1;
            kutuphane_tablo.CellContentClick += dataGridView2_CellContentClick;
            // 
            // Column4
            // 
            Column4.HeaderText = "Kitap Adı";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 90;
            // 
            // Column5
            // 
            Column5.HeaderText = "Yazar Adı";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // Column7
            // 
            Column7.HeaderText = "Durum";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 125;
            // 
            // eslesenkullanicilar
            // 
            eslesenkullanicilar.Controls.Add(dataGridView3);
            eslesenkullanicilar.Location = new Point(12, 242);
            eslesenkullanicilar.Name = "eslesenkullanicilar";
            eslesenkullanicilar.Size = new Size(429, 272);
            eslesenkullanicilar.TabIndex = 3;
            eslesenkullanicilar.TabStop = false;
            eslesenkullanicilar.Text = "Eşleşen kullanıcılar";
            eslesenkullanicilar.Enter += groupBox4_Enter;
            // 
            // dataGridView3
            // 
            dataGridView3.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Columns.AddRange(new DataGridViewColumn[] { Column8, Column9, Column10 });
            dataGridView3.Location = new Point(0, 26);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(423, 231);
            dataGridView3.TabIndex = 2;
            dataGridView3.CellContentClick += dataGridView3_CellContentClick;
            // 
            // Column8
            // 
            Column8.HeaderText = "Kullanıcı Adı";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.Width = 125;
            // 
            // Column9
            // 
            Column9.HeaderText = "İstiyor";
            Column9.MinimumWidth = 6;
            Column9.Name = "Column9";
            Column9.Width = 125;
            // 
            // Column10
            // 
            Column10.HeaderText = "Takasa Açtı";
            Column10.MinimumWidth = 6;
            Column10.Name = "Column10";
            Column10.Width = 125;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // takasonayla
            // 
            takasonayla.Location = new Point(149, 523);
            takasonayla.Name = "takasonayla";
            takasonayla.Size = new Size(140, 50);
            takasonayla.TabIndex = 5;
            takasonayla.Text = "Takası Onayla";
            takasonayla.UseVisualStyleBackColor = true;
            takasonayla.Click += takasonayla_Click;
            // 
            // istiyorum
            // 
            istiyorum.Location = new Point(497, 389);
            istiyorum.Name = "istiyorum";
            istiyorum.Size = new Size(117, 43);
            istiyorum.TabIndex = 6;
            istiyorum.Text = "İstiyorum";
            istiyorum.UseVisualStyleBackColor = true;
            istiyorum.Click += istiyorum_Click;
            // 
            // takasaac
            // 
            takasaac.Location = new Point(663, 389);
            takasaac.Name = "takasaac";
            takasaac.Size = new Size(123, 43);
            takasaac.TabIndex = 7;
            takasaac.Text = "Takasa Aç";
            takasaac.UseVisualStyleBackColor = true;
            takasaac.Click += takasaac_Click;
            // 
            // durumkaldir
            // 
            durumkaldir.Location = new Point(822, 389);
            durumkaldir.Name = "durumkaldir";
            durumkaldir.Size = new Size(136, 43);
            durumkaldir.TabIndex = 8;
            durumkaldir.Text = "Durumu Kaldır";
            durumkaldir.UseVisualStyleBackColor = true;
            durumkaldir.Click += durumkaldir_Click;
            // 
            // duzenle
            // 
            duzenle.Location = new Point(493, 389);
            duzenle.Name = "duzenle";
            duzenle.Size = new Size(123, 43);
            duzenle.TabIndex = 11;
            duzenle.Text = "Düzenle";
            duzenle.UseVisualStyleBackColor = true;
            duzenle.Visible = false;
            duzenle.Click += duzenle_Click;
            // 
            // kitapsil
            // 
            kitapsil.Location = new Point(650, 389);
            kitapsil.Name = "kitapsil";
            kitapsil.Size = new Size(136, 43);
            kitapsil.TabIndex = 12;
            kitapsil.Text = "Kitap Sil";
            kitapsil.UseVisualStyleBackColor = true;
            kitapsil.Visible = false;
            kitapsil.Click += kitapsil_Click;
            // 
            // kitapekle_groupbox
            // 
            kitapekle_groupbox.Controls.Add(admin_kitapekle_kaydet);
            kitapekle_groupbox.Controls.Add(admin_yazar_gir);
            kitapekle_groupbox.Controls.Add(admin_kitapadı_gir);
            kitapekle_groupbox.Controls.Add(label3);
            kitapekle_groupbox.Controls.Add(label4);
            kitapekle_groupbox.Location = new Point(477, 465);
            kitapekle_groupbox.Name = "kitapekle_groupbox";
            kitapekle_groupbox.Size = new Size(225, 127);
            kitapekle_groupbox.TabIndex = 13;
            kitapekle_groupbox.TabStop = false;
            kitapekle_groupbox.Text = "Kitap Ekle";
            kitapekle_groupbox.Visible = false;
            kitapekle_groupbox.Enter += kitapekle_groupbox_Enter;
            // 
            // admin_kitapekle_kaydet
            // 
            admin_kitapekle_kaydet.Location = new Point(47, 89);
            admin_kitapekle_kaydet.Name = "admin_kitapekle_kaydet";
            admin_kitapekle_kaydet.Size = new Size(119, 29);
            admin_kitapekle_kaydet.TabIndex = 11;
            admin_kitapekle_kaydet.Text = "Kaydet";
            admin_kitapekle_kaydet.UseVisualStyleBackColor = true;
            admin_kitapekle_kaydet.Click += admin_kitapekle_kaydet_Click;
            // 
            // admin_yazar_gir
            // 
            admin_yazar_gir.Location = new Point(83, 56);
            admin_yazar_gir.Name = "admin_yazar_gir";
            admin_yazar_gir.Size = new Size(125, 27);
            admin_yazar_gir.TabIndex = 10;
            admin_yazar_gir.TextChanged += admin_yazar_gir_TextChanged;
            // 
            // admin_kitapadı_gir
            // 
            admin_kitapadı_gir.Location = new Point(83, 20);
            admin_kitapadı_gir.Name = "admin_kitapadı_gir";
            admin_kitapadı_gir.Size = new Size(125, 27);
            admin_kitapadı_gir.TabIndex = 9;
            admin_kitapadı_gir.TextChanged += admin_kitapadı_gir_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 59);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 8;
            label3.Text = "Yazar";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 23);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 7;
            label4.Text = "Kitap Adı";
            // 
            // kullanicilar_groupbox
            // 
            kullanicilar_groupbox.Controls.Add(kullanicilar_tablo);
            kullanicilar_groupbox.Location = new Point(726, 445);
            kullanicilar_groupbox.Name = "kullanicilar_groupbox";
            kullanicilar_groupbox.Size = new Size(250, 177);
            kullanicilar_groupbox.TabIndex = 14;
            kullanicilar_groupbox.TabStop = false;
            kullanicilar_groupbox.Text = "Kullanıcılar";
            kullanicilar_groupbox.Visible = false;
            kullanicilar_groupbox.Enter += kullanicilar_groupbox_Enter;
            // 
            // kullanicilar_tablo
            // 
            kullanicilar_tablo.BackgroundColor = SystemColors.ControlLightLight;
            kullanicilar_tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kullanicilar_tablo.Columns.AddRange(new DataGridViewColumn[] { Kullanicilar });
            kullanicilar_tablo.Location = new Point(6, 20);
            kullanicilar_tablo.Name = "kullanicilar_tablo";
            kullanicilar_tablo.RowHeadersWidth = 51;
            kullanicilar_tablo.Size = new Size(244, 151);
            kullanicilar_tablo.TabIndex = 2;
            kullanicilar_tablo.CellContentClick += kullanicilar_tablo_CellContentClick;
            // 
            // Kullanicilar
            // 
            Kullanicilar.HeaderText = "Kullanıcılar";
            Kullanicilar.MinimumWidth = 6;
            Kullanicilar.Name = "Kullanicilar";
            Kullanicilar.Width = 180;
            // 
            // kullanicisil
            // 
            kullanicisil.Location = new Point(821, 389);
            kullanicisil.Name = "kullanicisil";
            kullanicisil.Size = new Size(149, 43);
            kullanicisil.TabIndex = 9;
            kullanicisil.Text = "Kullanıcı Sil";
            kullanicisil.UseVisualStyleBackColor = true;
            kullanicisil.Visible = false;
            kullanicisil.Click += button8_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1001, 634);
            Controls.Add(kullanicilar_groupbox);
            Controls.Add(kitapekle_groupbox);
            Controls.Add(kitapsil);
            Controls.Add(duzenle);
            Controls.Add(kullanicisil);
            Controls.Add(durumkaldir);
            Controls.Add(takasaac);
            Controls.Add(istiyorum);
            Controls.Add(takasonayla);
            Controls.Add(eslesenkullanicilar);
            Controls.Add(kutuphane_groupbox);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            kutuphane_groupbox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kutuphane_tablo).EndInit();
            eslesenkullanicilar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            kitapekle_groupbox.ResumeLayout(false);
            kitapekle_groupbox.PerformLayout();
            kullanicilar_groupbox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kullanicilar_tablo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox kutuphane_groupbox;
        private GroupBox eslesenkullanicilar;
        private TextBox textBox1;
        private Label label2;
        private Label label1;
        private ContextMenuStrip contextMenuStrip1;
        private Button admingirisi;
        private Button kullanicigrisi;
        private TextBox textBox2;
        private DataGridView kutuphane_tablo;
        private DataGridView dataGridView3;
        private DataGridViewTextBoxColumn Column6;
        private Button takasonayla;
        private Button uyeol;
        private Button istiyorum;
        private Button takasaac;
        private Button durumkaldir;
        private Button kitapekle;
        private Button duzenle;
        private Button kitapsil;
        private GroupBox kitapekle_groupbox;
        private Button admin_kitapekle_kaydet;
        private TextBox admin_yazar_gir;
        private TextBox admin_kitapadı_gir;
        private Label label3;
        private Label label4;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column7;
        private GroupBox kullanicilar_groupbox;
        private DataGridView kullanicilar_tablo;
        private DataGridViewTextBoxColumn Kullanicilar;
        private Button kullanicisil;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private Button cikisyap;
    }
}

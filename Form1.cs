using System.Collections.Generic;
using ClassLibrary;
using System.Linq;
using System;

namespace kitaptakas
{
    public partial class Form1 : Form
    {
        private List<Kitap> kitaplar = new List<Kitap>();
        private List<Kullanici> kullanicilar = new List<Kullanici>();
        private List<Takas> takaslar = new List<Takas>();

        private List<Takas> eslesmeler = new List<Takas>();

        private Admin admin = new Admin("admin", "12345");

        private Kullanici aktifKullanici;

        private Kitap duzenlenenKitap = null;

        private void OrnekVerileriYukle()
        {
            Kitap cleanCode = new Kitap("Clean Code", "Robert C. Martin");
            Kitap cppPrimer = new Kitap("C++ Primer", "Stanley B. Lippman");
            Kitap kitap1984 = new Kitap("1984", "George Orwell");
            Kitap hobbit = new Kitap("Hobbit", "J.R.R. Tolkien");
            Kitap dune = new Kitap("Dune", "Frank Herbert");
            Kitap sapiens = new Kitap("Sapiens", "Yuval Noah Harari");
            Kitap kurtMantoluMadonna = new Kitap("Kürk Mantolu Madonna", "Sabahattin Ali");
            Kitap sucVeCeza = new Kitap("Suç ve Ceza", "Fyodor Dostoyevski");
            Kitap donusum = new Kitap("Dönüşüm", "Franz Kafka");
            Kitap beyazDis = new Kitap("Beyaz Diş", "Jack London");

            kitaplar.Add(cleanCode);
            kitaplar.Add(cppPrimer);
            kitaplar.Add(kitap1984);
            kitaplar.Add(hobbit);
            kitaplar.Add(dune);
            kitaplar.Add(sapiens);
            kitaplar.Add(kurtMantoluMadonna);
            kitaplar.Add(sucVeCeza);
            kitaplar.Add(donusum);
            kitaplar.Add(beyazDis);

            NormalKullanici ali = new NormalKullanici("ali", "12345");
            NormalKullanici deniz = new NormalKullanici("deniz", "12345");
            NormalKullanici ece = new NormalKullanici("ece", "12345");
            NormalKullanici mert = new NormalKullanici("mert", "12345");
            NormalKullanici selin = new NormalKullanici("selin", "12345");
            NormalKullanici can = new NormalKullanici("can", "12345");
            NormalKullanici ayse = new NormalKullanici("ayse", "12345");
            NormalKullanici burak = new NormalKullanici("burak", "12345");
            NormalKullanici elif = new NormalKullanici("elif", "12345");
            NormalKullanici emre = new NormalKullanici("emre", "12345");

            ali.KitapIste(cleanCode);
            ali.KitabiTakasaAc(cppPrimer);

            deniz.KitabiTakasaAc(cleanCode);
            deniz.KitapIste(cppPrimer);

            ece.KitapIste(kitap1984);
            ece.KitabiTakasaAc(hobbit);

            mert.KitabiTakasaAc(kitap1984);
            mert.KitapIste(hobbit);

            selin.KitapIste(dune);
            selin.KitabiTakasaAc(sapiens);

            can.KitabiTakasaAc(dune);
            can.KitapIste(sapiens);

            ayse.KitapIste(kurtMantoluMadonna);
            burak.KitapIste(sucVeCeza);
            elif.KitapIste(donusum);
            emre.KitapIste(beyazDis);

            kullanicilar.Add(ali);
            kullanicilar.Add(deniz);
            kullanicilar.Add(ece);
            kullanicilar.Add(mert);
            kullanicilar.Add(selin);
            kullanicilar.Add(can);
            kullanicilar.Add(ayse);
            kullanicilar.Add(burak);
            kullanicilar.Add(elif);
            kullanicilar.Add(emre);
        }

        private void KullanicilariGoster()
        {
            kullanicilar_tablo.AllowUserToAddRows = false;
            kullanicilar_tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            kullanicilar_tablo.MultiSelect = false;

            kullanicilar_tablo.Columns.Clear();
            kullanicilar_tablo.Rows.Clear();

            kullanicilar_tablo.Columns.Add("KullaniciAdi", "Kullanıcı Adı");

            foreach (Kullanici kullanici in kullanicilar)
            {
                int satir = kullanicilar_tablo.Rows.Add(
                    kullanici.KullaniciAdi
                );

                kullanicilar_tablo.Rows[satir].Tag = kullanici;
            }
        }
        public Form1()
        {
            InitializeComponent();
            OrnekVerileriYukle();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) //kutuphane 
        {

        }

        private void EslesmeleriGoster()
        {
            eslesmeler.Clear();
            dataGridView3.Rows.Clear();

            if (aktifKullanici == null)
                return;

            dataGridView3.AllowUserToAddRows = false;
            dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView3.MultiSelect = false;

            foreach (Kullanici digerKullanici in kullanicilar)
            {
                if (digerKullanici.Id == aktifKullanici.Id)
                    continue;

                foreach (Kitap benimVerdigim in aktifKullanici.TakasaAcikKitaplar)
                {
                    foreach (Kitap benimIstedigim in aktifKullanici.IstedigiKitaplar)
                    {
                        bool digerKullaniciIstiyor =
                            digerKullanici.IstedigiKitaplar.Any(
                                k => k.Id == benimVerdigim.Id);

                        bool digerKullaniciVeriyor =
                            digerKullanici.TakasaAcikKitaplar.Any(
                                k => k.Id == benimIstedigim.Id);

                        if (digerKullaniciIstiyor && digerKullaniciVeriyor)
                        {
                            Takas yeniEslesme = new Takas(
                                aktifKullanici,
                                digerKullanici,
                                benimVerdigim,
                                benimIstedigim
                            );

                            eslesmeler.Add(yeniEslesme);

                            int satir = dataGridView3.Rows.Add(
                                digerKullanici.KullaniciAdi,
                                benimVerdigim.Ad,
                                benimIstedigim.Ad
                            );

                            dataGridView3.Rows[satir].Tag = yeniEslesme;
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e) //kullanıcı girisi
        {
            string kullaniciAdi = textBox1.Text.Trim();
            string sifre = textBox2.Text;

            Kullanici bulunanKullanici = kullanicilar.Find(
                k => k.KullaniciAdi == kullaniciAdi && k.Sifre == sifre
            );

            if (bulunanKullanici == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                return;
            }

            aktifKullanici = bulunanKullanici;
            KutuphaneGoster();
            EslesmeleriGoster();
            cikisyap.Visible = true;

            MessageBox.Show("Hoş geldin, " + aktifKullanici.KullaniciAdi + "!");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e) // kullanıcı sil
        {
            if (kullanicilar_tablo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silmek için bir kullanıcı seçin.");
                return;
            }

            Kullanici seciliKullanici =
                kullanicilar_tablo.SelectedRows[0].Tag as Kullanici;

            if (seciliKullanici == null || seciliKullanici is Admin)
            {
                MessageBox.Show("Bu kullanıcı silinemez.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                seciliKullanici.KullaniciAdi + " kullanıcısını silmek istiyor musunuz?",
                "Kullanıcı Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                kullanicilar.Remove(seciliKullanici);

                takaslar.RemoveAll(t =>
                    t.TeklifVeren.Id == seciliKullanici.Id ||
                    t.TeklifAlan.Id == seciliKullanici.Id);

                MessageBox.Show("Kullanıcı silindi!");

                KullanicilariGoster();
                EslesmeleriGoster();
            }
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void uyeol_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox1.Text.Trim();
            string sifre = textBox2.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!");
                return;
            }

            if (kullaniciAdi.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bu kullanıcı adı kullanılamaz!");
                return;
            }

            bool kullaniciMevcut = kullanicilar.Exists(
                k => k.KullaniciAdi.Equals(
                    kullaniciAdi, StringComparison.OrdinalIgnoreCase));

            if (kullaniciMevcut)
            {
                MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor!");
                return;
            }

            NormalKullanici yeniKullanici =
                new NormalKullanici(kullaniciAdi, sifre);

            kullanicilar.Add(yeniKullanici);

            MessageBox.Show("Üyelik başarıyla oluşturuldu! Giriş yapabilirsiniz.");
        }

        private void admingirisi_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox1.Text.Trim();
            string sifre = textBox2.Text;

            if (kullaniciAdi == "admin" && sifre == "12345")
            {
                aktifKullanici = null;

                kitapekle_groupbox.Visible = true;

                kullanicilar_groupbox.Visible = true;

                duzenle.Visible = true;

                kitapsil.Visible = true;

                kullanicisil.Visible = true;

                cikisyap.Visible = true;

                MessageBox.Show("Admin girişi başarılı!");
                KutuphaneGoster();
                KullanicilariGoster();
            }
            else
            {
                MessageBox.Show("Admin bilgileri hatalı!");
            }
        }

        private void KutuphaneGoster()
        {
            kutuphane_tablo.AllowUserToAddRows = false;
            kutuphane_tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            kutuphane_tablo.MultiSelect = false;

            kutuphane_tablo.Rows.Clear();

            foreach (Kitap kitap in kitaplar)
            {
                string durum = "";

                if (aktifKullanici != null)
                {
                    if (aktifKullanici.IstedigiKitaplar.Any(k => k.Id == kitap.Id))
                        durum = "İstiyorum";

                    else if (aktifKullanici.TakasaAcikKitaplar.Any(k => k.Id == kitap.Id))
                        durum = "Bendekini takas etmek istiyorum";
                }

                int satir = kutuphane_tablo.Rows.Add(
                    kitap.Ad,
                    kitap.Yazar,
                    durum
                );

                // Satırın hangi Kitap nesnesine ait olduğunu saklıyoruz.
                kutuphane_tablo.Rows[satir].Tag = kitap;
            }
        }

        private Kitap SeciliKitapGetir()
        {
            if (kutuphane_tablo.SelectedRows.Count == 0)
                return null;

            return kutuphane_tablo.SelectedRows[0].Tag as Kitap;
        }

        private void textBox1_TextChanged(object sender, EventArgs e) //kullanıcı ya da admin adı
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e) // şifre
        {

        }

        private void takasonayla_Click(object sender, EventArgs e)
        {
            if (aktifKullanici == null)
                return;

            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Önce bir eşleşme seçmelisiniz.");
                return;
            }

            Takas seciliTakas = dataGridView3.SelectedRows[0].Tag as Takas;

            if (seciliTakas == null)
                return;

            // Her iki kullanıcının da kitap durumlarını kaldır.
            seciliTakas.TeklifVeren.KitapDurumunuKaldir(seciliTakas.VerilenKitap);
            seciliTakas.TeklifVeren.KitapDurumunuKaldir(seciliTakas.AlinanKitap);

            seciliTakas.TeklifAlan.KitapDurumunuKaldir(seciliTakas.VerilenKitap);
            seciliTakas.TeklifAlan.KitapDurumunuKaldir(seciliTakas.AlinanKitap);

            // Takası tamamla ve kayıt listesine ekle.
            seciliTakas.TakasiTamamla();
            takaslar.Add(seciliTakas);

            MessageBox.Show("Takas başarıyla tamamlandı!");

            // Tabloları güncelle.
            KutuphaneGoster();
            EslesmeleriGoster();
        }

        private void duzenle_Click(object sender, EventArgs e)
        {
            Kitap kitap = SeciliKitapGetir();

            if (kitap == null)
            {
                MessageBox.Show("Düzenlemek için bir kitap seçin.");
                return;
            }

            duzenlenenKitap = kitap;

            admin_kitapadı_gir.Text = kitap.Ad;
            admin_yazar_gir.Text = kitap.Yazar;

            MessageBox.Show("Kitap bilgilerini düzenleyip Kaydet'e basın.");
        }

        private void kitapsil_Click(object sender, EventArgs e)
        {
            Kitap kitap = SeciliKitapGetir();

            if (kitap == null)
            {
                MessageBox.Show("Silmek için bir kitap seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                kitap.Ad + " kitabını silmek istediğinize emin misiniz?",
                "Kitap Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                kitaplar.Remove(kitap);

                foreach (Kullanici kullanici in kullanicilar)
                {
                    kullanici.KitapDurumunuKaldir(kitap);
                }

                // Bu kitabı içeren tamamlanmamış eşleşmeleri kaldır.
                eslesmeler.RemoveAll(t =>
                    t.VerilenKitap.Id == kitap.Id ||
                    t.AlinanKitap.Id == kitap.Id);

                MessageBox.Show("Kitap silindi!");

                KutuphaneGoster();
                EslesmeleriGoster();
            }
        }

        private void istiyorum_Click(object sender, EventArgs e)
        {
            if (aktifKullanici == null)
                return;

            Kitap kitap = SeciliKitapGetir();

            if (kitap == null)
            {
                MessageBox.Show("Önce bir kitap seçmelisiniz.");
                return;
            }

            aktifKullanici.KitapIste(kitap);

            KutuphaneGoster();
            EslesmeleriGoster();
        }

        private void takasaac_Click(object sender, EventArgs e)
        {
            if (aktifKullanici == null)
                return;

            Kitap kitap = SeciliKitapGetir();

            if (kitap == null)
            {
                MessageBox.Show("Önce bir kitap seçmelisiniz.");
                return;
            }

            aktifKullanici.KitabiTakasaAc(kitap);

            KutuphaneGoster();
            EslesmeleriGoster();
        }

        private void durumkaldir_Click(object sender, EventArgs e)
        {
            if (aktifKullanici == null)
                return;

            Kitap kitap = SeciliKitapGetir();

            if (kitap == null)
            {
                MessageBox.Show("Önce bir kitap seçmelisiniz.");
                return;
            }

            aktifKullanici.KitapDurumunuKaldir(kitap);

            KutuphaneGoster();
            EslesmeleriGoster();
        }

        private void admin_kitapadı_gir_TextChanged(object sender, EventArgs e)
        {

        }

        private void admin_yazar_gir_TextChanged(object sender, EventArgs e)
        {

        }

        private void admin_kitapekle_kaydet_Click(object sender, EventArgs e)
        {
            string ad = admin_kitapadı_gir.Text.Trim();
            string yazar = admin_yazar_gir.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad) ||
                string.IsNullOrWhiteSpace(yazar))
            {
                MessageBox.Show("Kitap adı ve yazar boş bırakılamaz!");
                return;
            }

            if (duzenlenenKitap != null)
            {
                duzenlenenKitap.Ad = ad;
                duzenlenenKitap.Yazar = yazar;

                duzenlenenKitap = null;

                MessageBox.Show("Kitap başarıyla güncellendi!");
            }
            else
            {
                Kitap yeniKitap = new Kitap(ad, yazar);
                kitaplar.Add(yeniKitap);

                MessageBox.Show("Kitap başarıyla eklendi!");
            }

            admin_kitapadı_gir.Clear();
            admin_yazar_gir.Clear();

            KutuphaneGoster();
            EslesmeleriGoster();
        }

        private void kullanicilar_tablo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e) // eşleşen kullanıcılar tablosu - sütunlar: kullanıcı adı, istiyor, takasa açtı
        {

        }

        private void kitapekle_groupbox_Enter(object sender, EventArgs e)
        {

        }

        private void kullanicilar_groupbox_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e) // çıkış yap butonu
        {
            aktifKullanici = null;
            duzenlenenKitap = null;

            textBox1.Clear();
            textBox2.Clear();

            kutuphane_tablo.Rows.Clear();
            dataGridView3.Rows.Clear();
            kullanicilar_tablo.Rows.Clear();

            kitapekle_groupbox.Visible = false;
            kullanicilar_groupbox.Visible = false;
            cikisyap.Visible = false;
            duzenle.Visible = false;
            kullanicisil.Visible = false;
            kitapsil.Visible = false;

            MessageBox.Show("Çıkış yapıldı.");
        }

        private void kutuphane_groupbox_Enter(object sender, EventArgs e)
        {

        }
    }
}

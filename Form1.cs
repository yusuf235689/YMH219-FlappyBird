using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        GameState durum = new GameState();
        Random rastgele = new Random();
        string skorDosyasi = "highscore.txt";

        public Form1()
        {
            InitializeComponent();
            EnYuksekSkoruYukle();
            OyunuHazirla();
        }

        private void EnYuksekSkoruYukle()
        {
            if (File.Exists(skorDosyasi) && int.TryParse(File.ReadAllText(skorDosyasi), out int kayitliSkor))
            {
                durum.EnYuksekSkor = kayitliSkor;
            }
        }

        private void EnYuksekSkoruKaydet()
        {
            if (durum.Skor > durum.EnYuksekSkor)
            {
                durum.EnYuksekSkor = durum.Skor;
                File.WriteAllText(skorDosyasi, durum.EnYuksekSkor.ToString());
            }
        }

        private void OyunuHazirla()
        {
            durum.Sifirla();

            lblSkor.Text = $"Skor: 0 | En Yüksek: {durum.EnYuksekSkor}";
            lblMesaj.Text = "Başlamak için SPACE tuşuna basınız.";
            lblMesaj.Visible = true;
            btnYenidenBaslat.Visible = false;

            pbKus.Location = new Point(120, 220);

            BoruSetiKonumlandir(pbBoruUst1, pbBoruAlt1, 450);
            BoruSetiKonumlandir(pbBoruUst2, pbBoruAlt2, 850);

            tmrOyun.Stop();
        }

        private void BoruSetiKonumlandir(PictureBox ustBoru, PictureBox altBoru, int xKonumu)
        {
            int boslukMiktari = 155;
            int ustBoruYuksekligi = rastgele.Next(70, 260);

            ustBoru.Location = new Point(xKonumu, 0);
            ustBoru.Size = new Size(70, ustBoruYuksekligi);

            int altBoruY = ustBoruYuksekligi + boslukMiktari;
            int altBoruYuksekligi = pbZemin.Top - altBoruY;
            if (altBoruYuksekligi < 40) altBoruYuksekligi = 40;

            altBoru.Location = new Point(xKonumu, altBoruY);
            altBoru.Size = new Size(70, altBoruYuksekligi);
        }

        private void tmrOyun_Tick(object sender, EventArgs e)
        {
            pbKus.Top += durum.YerCekimi;
            if (durum.YerCekimi < 10)
            {
                durum.YerCekimi += 1;
            }

            pbBoruUst1.Left -= durum.BoruHizi;
            pbBoruAlt1.Left -= durum.BoruHizi;
            pbBoruUst2.Left -= durum.BoruHizi;
            pbBoruAlt2.Left -= durum.BoruHizi;

            if (pbBoruUst1.Right < 0)
            {
                BoruSetiKonumlandir(pbBoruUst1, pbBoruAlt1, 800);
                durum.Boru1PuanVerdi = false;
            }

            if (pbBoruUst2.Right < 0)
            {
                BoruSetiKonumlandir(pbBoruUst2, pbBoruAlt2, 800);
                durum.Boru2PuanVerdi = false;
            }

            if (!durum.Boru1PuanVerdi && pbBoruUst1.Right < pbKus.Left)
            {
                SkorArtir();
                durum.Boru1PuanVerdi = true;
            }

            if (!durum.Boru2PuanVerdi && pbBoruUst2.Right < pbKus.Left)
            {
                SkorArtir();
                durum.Boru2PuanVerdi = true;
            }

            if (pbKus.Bounds.IntersectsWith(pbBoruUst1.Bounds) ||
                pbKus.Bounds.IntersectsWith(pbBoruAlt1.Bounds) ||
                pbKus.Bounds.IntersectsWith(pbBoruUst2.Bounds) ||
                pbKus.Bounds.IntersectsWith(pbBoruAlt2.Bounds) ||
                pbKus.Bounds.IntersectsWith(pbZemin.Bounds) ||
                pbKus.Top < 0)
            {
                OyunuBitir();
            }
        }

        private void SkorArtir()
        {
            durum.Skor++;
            lblSkor.Text = $"Skor: {durum.Skor} | En Yüksek: {durum.EnYuksekSkor}";

            // Her 5 puanda bir oyun hızını artır (İsteğe bağlı geliştirme)
            if (durum.Skor % 5 == 0 && durum.BoruHizi < 13)
            {
                durum.BoruHizi++;
            }
        }

        private void OyunuBitir()
        {
            tmrOyun.Stop();
            durum.OyunBitti = true;
            EnYuksekSkoruKaydet();

            lblSkor.Text = $"Skor: {durum.Skor} | En Yüksek: {durum.EnYuksekSkor}";
            lblMesaj.Text = $"Oyun Bitti! Skorunuz: {durum.Skor}";
            lblMesaj.Visible = true;
            btnYenidenBaslat.Visible = true;
            btnYenidenBaslat.BringToFront();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (durum.OyunBitti) return;

                if (!durum.OyunBasladi)
                {
                    durum.OyunBasladi = true;
                    lblMesaj.Visible = false;
                    tmrOyun.Start();
                }

                durum.YerCekimi = -10;
            }
        }

        private void btnYenidenBaslat_Click(object sender, EventArgs e)
        {
            OyunuHazirla();
            this.Focus();
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication8
{
    public partial class Form1 : Form
    {
        private const int KOLONE = 4;
        private const int REDOVI = 3;
        private const int BROJ_KARATA = KOLONE * REDOVI;
        private const int SIRINA_KARTE = 80;
        private const int VISINA_KARTE = 80;
        private const int RAZMAK = 10;
        private const int TABLA_X = 30;
        private const int TABLA_Y = 60;

        private Button[] karte;
        private int[] vrednostiKarata;      
        private bool[] okrenute;            
        private bool[] pogodene;            
        private int prvaOkrenuta = -1;
        private int drugaOkrenuta = -1;
        private bool cekaNaVracanje = false;
        private int brojPokusaja = 0;
        private int brojPogodaka = 0;
        private bool igraZapoceta = false;

        private readonly string[] imenaLikova = {"Jovas", "Stanko", "Zuman", "Mile", "Zuvic", "Gleba"};

        private readonly Color[] bojeKarata = {
            Color.FromArgb(139, 90, 43),
            Color.FromArgb(200, 180, 120),
            Color.FromArgb(150, 30, 30),
            Color.FromArgb(80, 60, 40),
            Color.FromArgb(160, 100, 60),
            Color.FromArgb(70, 120, 70)
        };

        private Label natpisPokusaji;
        private Label natpisPogodaci;
        private Button dugmeStart;
        private Label natpisNaslov;
        private Panel panelTable;
        private System.Windows.Forms.Timer tajmerVracanja;

        public Form1()
        {
            InitializeComponent();
            PodesiFormu();
            PodesiInterfejs();
            PodesiTajmer();
        }

        private void PodesiFormu()
        {
            this.Text = "Ice Age MEMO";
            this.Size = new Size(430, 440);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(100, 160, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void PodesiInterfejs()
        {
            natpisNaslov = new Label();
            natpisNaslov.Text = "Ice Age MEMO";
            natpisNaslov.Font = new Font("Impact", 20, FontStyle.Bold);
            natpisNaslov.ForeColor = Color.White;
            natpisNaslov.BackColor = Color.Transparent;
            natpisNaslov.AutoSize = false;
            natpisNaslov.TextAlign = ContentAlignment.MiddleCenter;
            natpisNaslov.Location = new Point(0, 8);
            natpisNaslov.Size = new Size(420, 40);
            this.Controls.Add(natpisNaslov);

            int sirinaTable = KOLONE * (SIRINA_KARTE + RAZMAK) - RAZMAK;
            int visinaTable = REDOVI * (VISINA_KARTE + RAZMAK) - RAZMAK;

            panelTable = new Panel();
            panelTable.Location = new Point(TABLA_X, TABLA_Y);
            panelTable.Size = new Size(sirinaTable, visinaTable);
            panelTable.BackColor = Color.Transparent;
            this.Controls.Add(panelTable);

            int yStatistike = TABLA_Y + visinaTable + 14;

            natpisPokusaji = new Label();
            natpisPokusaji.Text = "Broj pokusaja   0";
            natpisPokusaji.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            natpisPokusaji.ForeColor = Color.White;
            natpisPokusaji.BackColor = Color.Transparent;
            natpisPokusaji.AutoSize = true;
            natpisPokusaji.Location = new Point(TABLA_X, yStatistike);
            this.Controls.Add(natpisPokusaji);

            natpisPogodaci = new Label();
            natpisPogodaci.Text = "Broj pogodaka   0";
            natpisPogodaci.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            natpisPogodaci.ForeColor = Color.White;
            natpisPogodaci.BackColor = Color.Transparent;
            natpisPogodaci.AutoSize = true;
            natpisPogodaci.Location = new Point(TABLA_X + 180, yStatistike);
            this.Controls.Add(natpisPogodaci);

            dugmeStart = new Button();
            dugmeStart.Text = "Start";
            dugmeStart.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dugmeStart.ForeColor = Color.FromArgb(30, 60, 100);
            dugmeStart.BackColor = Color.FromArgb(180, 220, 255);
            dugmeStart.FlatStyle = FlatStyle.Flat;
            dugmeStart.Location = new Point(TABLA_X, yStatistike + 30);
            dugmeStart.Size = new Size(sirinaTable, 34);
            dugmeStart.Cursor = Cursors.Hand;
            dugmeStart.FlatAppearance.BorderColor = Color.FromArgb(100, 150, 210);
            dugmeStart.FlatAppearance.BorderSize = 2;
            dugmeStart.Click += new EventHandler(DugmeStart_Klik);
            this.Controls.Add(dugmeStart);

            karte = new Button[BROJ_KARATA];
            for (int i = 0; i < BROJ_KARATA; i++)
            {
                int kolona = i % KOLONE;
                int red = i / KOLONE;

                Button dugme = new Button();
                dugme.Size = new Size(SIRINA_KARTE, VISINA_KARTE);
                dugme.Location = new Point(kolona * (SIRINA_KARTE + RAZMAK), red * (VISINA_KARTE + RAZMAK));
                dugme.Tag = i;
                dugme.FlatStyle = FlatStyle.Flat;
                dugme.BackColor = Color.FromArgb(230, 140, 30);
                dugme.ForeColor = Color.White;
                dugme.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                dugme.Text = "";
                dugme.Cursor = Cursors.Hand;
                dugme.Enabled = false;
                dugme.FlatAppearance.BorderColor = Color.FromArgb(200, 110, 10);
                dugme.FlatAppearance.BorderSize = 2;
                dugme.Click += new EventHandler(Karta_Klik);
                panelTable.Controls.Add(dugme);
                karte[i] = dugme;
            }
        }

        private void PodesiTajmer()
        {
            tajmerVracanja = new System.Windows.Forms.Timer();
            tajmerVracanja.Interval = 900;
            tajmerVracanja.Tick += new EventHandler(TajmerVracanja_Tick);
        }

        private void DugmeStart_Klik(object sender, EventArgs e)
        {
            ZapocniIgru();
        }

        private void ZapocniIgru()
        {
            brojPokusaja = 0;
            brojPogodaka = 0;
            prvaOkrenuta = -1;
            drugaOkrenuta = -1;
            cekaNaVracanje = false;
            igraZapoceta = true;
            tajmerVracanja.Stop();

            AzurirajStatistiku();
            IzmesajKarte();
            ResetuiSveKarte();
        }

        private void IzmesajKarte()
        {
            vrednostiKarata = new int[BROJ_KARATA];
            for (int i = 0; i < BROJ_KARATA / 2; i++)
            {
                vrednostiKarata[i * 2] = i;
                vrednostiKarata[i * 2 + 1] = i;
            }

            Random slucajan = new Random();
            for (int i = BROJ_KARATA - 1; i > 0; i--)
            {
                int j = slucajan.Next(i + 1);
                int privremeno = vrednostiKarata[i];
                vrednostiKarata[i] = vrednostiKarata[j];
                vrednostiKarata[j] = privremeno;
            }

            okrenute = new bool[BROJ_KARATA];
            pogodene = new bool[BROJ_KARATA];
        }

        private void ResetuiSveKarte()
        {
            for (int i = 0; i < BROJ_KARATA; i++)
            {
                karte[i].BackColor = Color.FromArgb(230, 140, 30);
                karte[i].ForeColor = Color.White;
                karte[i].Text = "";
                karte[i].Enabled = true;
                karte[i].Font = new Font("Segoe UI", 14, FontStyle.Bold);
                karte[i].FlatAppearance.BorderColor = Color.FromArgb(200, 110, 10);
            }
        }

        private void Karta_Klik(object sender, EventArgs e)
        {
            if (!igraZapoceta || cekaNaVracanje) return;

            int indeks = (int)((Button)sender).Tag;
            if (okrenute[indeks] || pogodene[indeks]) return;

            OkreniKartu(indeks, true);

            if (prvaOkrenuta == -1)
            {
                prvaOkrenuta = indeks;
            }
            else
            {
                drugaOkrenuta = indeks;
                brojPokusaja++;
                AzurirajStatistiku();
                OnemoguciBezPogodenih();

                if (vrednostiKarata[prvaOkrenuta] == vrednostiKarata[drugaOkrenuta])
                {
                    brojPogodaka++;
                    pogodene[prvaOkrenuta] = true;
                    pogodene[drugaOkrenuta] = true;
                    karte[prvaOkrenuta].BackColor = Color.FromArgb(60, 180, 80);
                    karte[drugaOkrenuta].BackColor = Color.FromArgb(60, 180, 80);
                    karte[prvaOkrenuta].FlatAppearance.BorderColor = Color.FromArgb(30, 140, 50);
                    karte[drugaOkrenuta].FlatAppearance.BorderColor = Color.FromArgb(30, 140, 50);
                    prvaOkrenuta = -1;
                    drugaOkrenuta = -1;
                    AzurirajStatistiku();
                    OmoguciBezPogodenih();

                    if (brojPogodaka == BROJ_KARATA / 2)
                    {
                        igraZapoceta = false;
                        MessageBox.Show(
                            "Cestitamo!\n\nSve si pronasao/la u " + brojPokusaja.ToString() + " pokusaja!",
                            "Ice Age MEMO - Pobeda!",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                else
                {
                    
                    cekaNaVracanje = true;
                    tajmerVracanja.Start();
                }
            }
        }

        private void OkreniKartu(int indeks, bool licomNagore)
        {
            okrenute[indeks] = licomNagore;
            if (licomNagore)
            {
                int vrednost = vrednostiKarata[indeks];
                karte[indeks].BackColor = bojeKarata[vrednost];
                karte[indeks].Text = imenaLikova[vrednost];
                karte[indeks].Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else
            {
                karte[indeks].BackColor = Color.FromArgb(230, 140, 30);
                karte[indeks].Text = "";
                karte[indeks].Font = new Font("Segoe UI", 14, FontStyle.Bold);
                karte[indeks].FlatAppearance.BorderColor = Color.FromArgb(200, 110, 10);
            }
        }

        private void TajmerVracanja_Tick(object sender, EventArgs e)
        {
            tajmerVracanja.Stop();
            OkreniKartu(prvaOkrenuta, false);
            OkreniKartu(drugaOkrenuta, false);
            okrenute[prvaOkrenuta] = false;
            okrenute[drugaOkrenuta] = false;
            prvaOkrenuta = -1;
            drugaOkrenuta = -1;
            cekaNaVracanje = false;
            OmoguciBezPogodenih();
        }

        private void OnemoguciBezPogodenih()
        {
            for (int i = 0; i < BROJ_KARATA; i++)
                if (!pogodene[i]) karte[i].Enabled = false;
        }

        private void OmoguciBezPogodenih()
        {
            for (int i = 0; i < BROJ_KARATA; i++)
                if (!pogodene[i]) karte[i].Enabled = true;
        }

        private void AzurirajStatistiku()
        {
            natpisPokusaji.Text = "Broj pokusaja   " + brojPokusaja.ToString();
            natpisPogodaci.Text = "Broj pogodaka   " + brojPogodaka.ToString();
        }
    }
}
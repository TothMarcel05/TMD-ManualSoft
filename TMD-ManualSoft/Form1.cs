using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;

namespace TMD_ManualSoft
{
    public partial class Form1 : Form
    {
        public class Eszkoz
        {
            public string nev, leiras, helyszin, nyelv, kepUtvonal, manualPdfPath;
            public Eszkoz(string n, string l, string h, string ny, string k, string m)
            {
                nev = n; leiras = l; helyszin = h; nyelv = ny; kepUtvonal = k; manualPdfPath = m;
            }
        }

        public List<Eszkoz> eszkozLista = new List<Eszkoz>();

        string manualPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Manuals");
        string szamlaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Szamla");
        string adatokPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Adatok");

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "TMD-ManualSoft - Digitális Iratrendező v1.0";
            pbKep.SizeMode = PictureBoxSizeMode.StretchImage;
            lblNevv.Visible = false;
            lblHelyy.Visible = false;
            lblTipuss.Visible = false;

            lblNev.Text = "";
            lblHely.Text = "";
            lblTipus.Text = "";
            lbLeiras.Items.Clear();

            btnReszletek.Enabled = false;
            btnSzamla.Enabled = false;

            btnReszletek.Text = "Kézikönyv megnyitása (PDF)";
            btnSzamla.Text = "Számla megnyitása (PDF)";

            this.FormClosing += Form1_FormClosing;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Adatfeltoltes();

            cbRendezes.Items.Clear();
            cbRendezes.Items.AddRange(new string[] { "Összes nyelv", "Magyar", "Angol", "Német", "Magyar/Német" });
            cbRendezes.SelectedIndex = 0;

            lbNavigacio.SelectedValueChanged += LbNavigacio_SelectedValueChanged;
            btnReszletek.Click += BtnKezikonyv_Click;
            btnSzamla.Click += BtnSzamla_Click;
            tbKereso.TextChanged += (s, ev) => ListaFrissites();
            cbRendezes.SelectedIndexChanged += (s, ev) => ListaFrissites();
            tbHozzaadas.KeyDown += TbHozzaadas_KeyDown;

            ListaFrissites();
        }

        private void Adatfeltoltes()
        {
            string[] nevek = {
                "Bosch Serie 6 mosógép", "Samsung QLED Q70C TV", "Whirlpool MWP 303 M mikro",
                "TP-Link Archer AX55 router", "Daikin Sensira klíma", "LG GBB72 hűtő",
                "DeLonghi Magnifica S kávéfőző", "ASUS ROG Strix G15 laptop",
                "Philips Performer Silent porszívó", "Siemens iQ300 mosogatógép", "Electrolux Bridge főzőlap"
            };

            string[] helyek = { "Fürdőszoba", "Nappali", "Konyha", "Előszoba", "Hálószoba", "Konyha", "Konyha", "Dolgozószoba", "Kamra", "Konyha", "Konyha" };
            string[] nyelvek = { "Magyar", "Angol", "Magyar", "Angol", "Magyar", "Magyar", "Magyar/Német", "Angol", "Magyar", "Német", "Magyar" };

            for (int i = 0; i < nevek.Length; i++)
            {
                string egyediLeiras = LeirasGeneralasa(nevek[i]);
                string pdfUtvonal = Path.Combine(manualPath, nevek[i] + ".pdf");
                string imgUtvonal = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nevek[i] + ".jpg");

                eszkozLista.Add(new Eszkoz(
                    nevek[i],
                    egyediLeiras,
                    helyek[i],
                    nyelvek[i],
                    imgUtvonal,
                    pdfUtvonal
                ));
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (var item in eszkozLista)
            {
                string fajlNev = Path.Combine(adatokPath, item.nev + ".txt");
                string tartalom = $"Eszköz: {item.nev}\r\nHelyiség: {item.helyszin}\r\nNyelv: {item.nyelv}\r\n\r\nLeírás és hibajelzések:\r\n{item.leiras}";

                File.WriteAllText(fajlNev, tartalom, Encoding.UTF8);
            }
        }

        private void LbNavigacio_SelectedValueChanged(object sender, EventArgs e)
        {
            lblNevv.Visible = true;
            lblHelyy.Visible = true;
            lblTipuss.Visible = true;
            if (lbNavigacio.SelectedItem == null) return;

            var item = eszkozLista.FirstOrDefault(x => x.nev == lbNavigacio.SelectedItem.ToString());

            if (item != null)
            {
                lblNev.Text = item.nev;
                lblHely.Text = item.helyszin;
                lblTipus.Text = item.nyelv;

                lblNevv.Text = "Eszköz: ";
                lblHelyy.Text = "Helyiség: ";
                lblTipuss.Text = "Nyelv: ";

                lbLeiras.Items.Clear();
                foreach (string sor in item.leiras.Split('\n')) lbLeiras.Items.Add(sor);

                if (File.Exists(item.kepUtvonal)) pbKep.Image = Image.FromFile(item.kepUtvonal);
                else pbKep.Image = null;

                btnReszletek.Enabled = File.Exists(item.manualPdfPath);

                string szamlaFajlNev = Path.Combine(szamlaPath, item.nev + "szamla.pdf");
                btnSzamla.Enabled = File.Exists(szamlaFajlNev);
            }
        }

        private void BtnKezikonyv_Click(object sender, EventArgs e)
        {
            if (lbNavigacio.SelectedItem == null) return;
            var item = eszkozLista.FirstOrDefault(x => x.nev == lbNavigacio.SelectedItem.ToString());

            if (item != null && File.Exists(item.manualPdfPath))
            {
                Process.Start(new ProcessStartInfo(item.manualPdfPath) { UseShellExecute = true });
            }
        }

        private void BtnSzamla_Click(object sender, EventArgs e)
        {
            if (lbNavigacio.SelectedItem == null) return;

            string eszkozNev = lbNavigacio.SelectedItem.ToString();
            string teljesUtvonal = Path.Combine(szamlaPath, eszkozNev + "szamla.pdf");

            if (File.Exists(teljesUtvonal))
            {
                Process.Start(new ProcessStartInfo(teljesUtvonal) { UseShellExecute = true });
            }
            else
            {
                MessageBox.Show("A keresett számla nem található: " + Path.GetFileName(teljesUtvonal));
            }
        }

        private void ListaFrissites()
        {
            lbNavigacio.Items.Clear();
            string keresett = tbKereso.Text.ToLower();
            string szurtNyelv = cbRendezes.SelectedItem?.ToString() ?? "Összes nyelv";

            foreach (var item in eszkozLista)
            {
                bool nevMatch = item.nev.ToLower().Contains(keresett);
                bool nyelvMatch = szurtNyelv == "Összes nyelv" || item.nyelv.Contains(szurtNyelv);

                if (nevMatch && nyelvMatch)
                {
                    lbNavigacio.Items.Add(item.nev);
                }
            }
        }

        private void TbHozzaadas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string ujNev = tbHozzaadas.Text.Trim();
                if (string.IsNullOrEmpty(ujNev)) return;

                string ujPdf = Path.Combine(manualPath, ujNev + ".pdf");
                eszkozLista.Add(new Eszkoz(ujNev, LeirasGeneralasa(ujNev), "Ismeretlen", "Magyar", "", ujPdf));

                ListaFrissites();
                tbHozzaadas.Clear();
                MessageBox.Show($"{ujNev} sikeresen hozzáadva!");
            }
        }

        private string LeirasGeneralasa(string eszkozNev)
        {
            switch (eszkozNev)
            {
                case "Bosch Serie 6 mosógép":
                    return "HIBAJELZÉSEK ÉS MEGOLDÁSOK:\n" +
                           "E18: Szivattyú eldugult. Tisztítsa ki a szűrőt!\n" +
                           "E23: Aquastop aktiválódott. Zárja el a csapot!\n" +
                           "F21: Motorhiba. Forduljon szervizhez!\n" +
                           "KARBANTARTÁS:\n" +
                           "- Havonta egyszer 90°C-os tisztítómosás.\n" +
                           "- A dobajtót hagyja nyitva a penész ellen.\n" +
                           "- Ellenőrizze a gumitömítést aprópénz után.";

                case "Samsung QLED Q70C TV":
                    return "PROBLÉMAMEGOLDÁS:\n" +
                           "Sötét kép: Ellenőrizze az Eco-megoldás beállításait.\n" +
                           "Nincs hang: Ellenőrizze a HDMI kábelt és a kimenetet.\n" +
                           "Villogó LED: Tápellátási hiba vagy szoftveres akadás.\n" +
                           "TIPPEK:\n" +
                           "- Szoftverfrissítés: Beállítások -> Támogatás.\n" +
                           "- Újraindítás: Tartsa nyomva a távirányító bekapcsoló gombját.\n" +
                           "- Tisztítás: Csak száraz mikroszálas kendővel!";

                case "Daikin Sensira klíma":
                    return "HIBAKÓDOK (Távirányító 'Cancel' gombbal olvasható):\n" +
                           "U0: Hűtőközeg hiány (szivárgás gyanú).\n" +
                           "A6: Ventilátor motor túlterhelés.\n" +
                           "L5: Inverter hiba.\n" +
                           "FONTOS:\n" +
                           "- Szűrők tisztítása kéthetente javasolt!\n" +
                           "- Évi 2 szakszervizes karbantartás kötelező.\n" +
                           "- Ne takarja le a kültéri egységet.";

                case "DeLonghi Magnifica S kávéfőző":
                    return "JELZŐFÉNYEK:\n" +
                           "Folyamatos piros 'Tartály': Töltse fel vízzel!\n" +
                           "Villogó piros 'Felkiáltójel': A főzőegység nincs a helyén.\n" +
                           "Villogó 'Gőz': Vízkőmentesítés szükséges!\n" +
                           "KARBANTARTÁS:\n" +
                           "- A főzőegységet hetente öblítse el folyó víz alatt!\n" +
                           "- Csak DeLonghi EcoDecalk folyadékot használjon.\n" +
                           "- Olajos kávészemet ne tegyen a darálóba.";

                case "LG GBB72 hűtő":
                    return "HIBAKERESÉS:\n" +
                           "E FF: Fagyasztó ventilátor hiba.\n" +
                           "E CF: Kondenzátor ventilátor hiba.\n" +
                           "E Od: Kijelző kommunikációs hiba.\n" +
                           "HASZNÁLAT:\n" +
                           "- Smart Diagnosis: LG ThinQ appal beolvasható.\n" +
                           "- A hátfaltól tartson legalább 5 cm távolságot.\n" +
                           "- A No Frost ellenére évi egy portalanítás javasolt.";

                case "Siemens iQ300 mosogatógép":
                    return "HIBAKÓDOK:\n" +
                           "E15: Víz került az alsó tálcába (szivárgás).\n" +
                           "E22: A szűrő eldugult vagy a szivattyúfedél laza.\n" +
                           "E24: Ürítési hiba (megtört leeresztő tömlő).\n" +
                           "TIPPEK:\n" +
                           "- Használjon rendszeresen géptisztító sót.\n" +
                           "- A szórókarok lyukait ellenőrizze havonta.\n" +
                           "- Csak teljesen teli géppel indítsa az Eco programot.";

                default:
                    return "ÁLTALÁNOS ÚTMUTATÓ:\n" +
                           "- Ellenőrizze a tápellátást.\n" +
                           "- Olvassa el a PDF kézikönyvet a részletekért.\n" +
                           "- Garanciális hiba esetén keresse a szervizt.\n" +
                           "Tulajdonos: Tóth Marcel Dániel";
            }
        }
    }
}
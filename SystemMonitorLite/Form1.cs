using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace SystemMonitorLite
{
    public partial class Form1 : Form
    {
        private List<SurecBilgisi> surecler = new List<SurecBilgisi>();
        private PerformanceCounter cpuCounter;
        private string siralamaKolonu = "colBellek";
        private bool siralamaArtan = false;
        private int surecYenilemeSayaci = 0;
        private bool ilkYuklemeTamamlandi = false;

        public class SurecBilgisi
        {
            public string SurecAdi { get; set; }
            public int PID { get; set; }
            public string BellekKullanimi { get; set; }
            public string PencereBasligi { get; set; }

            public SurecBilgisi()
            {
                SurecAdi = "";
                BellekKullanimi = "";
                PencereBasligi = "";
            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataGridViewiHazirla();
            SistemIzlemeyiHazirla();

            chkOtomatikYenile.Checked = true;
            lblDurum.Text = "Veriler yukleniyor...";
        }
        private void SistemIzlemeyiHazirla()
        {
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            cpuCounter.NextValue();
        }
        private void DataGridViewiHazirla()
        {
            dgvSurecler.AutoGenerateColumns = false;
            dgvSurecler.Columns.Clear();

            dgvSurecler.EnableHeadersVisualStyles = false;
            dgvSurecler.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(47, 49, 54);
            dgvSurecler.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvSurecler.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(39, 42, 45);
            dgvSurecler.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvSurecler.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(88, 101, 242);
            dgvSurecler.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            DataGridViewTextBoxColumn colSurecAdi = new DataGridViewTextBoxColumn();
            colSurecAdi.Name = "colSurecAdi";
            colSurecAdi.HeaderText = "Surec Adi";
            colSurecAdi.DataPropertyName = "SurecAdi";
            colSurecAdi.SortMode = DataGridViewColumnSortMode.Programmatic;

            DataGridViewTextBoxColumn colPid = new DataGridViewTextBoxColumn();
            colPid.Name = "colPid";
            colPid.HeaderText = "PID";
            colPid.DataPropertyName = "PID";
            colPid.SortMode = DataGridViewColumnSortMode.Programmatic;

            DataGridViewTextBoxColumn colBellek = new DataGridViewTextBoxColumn();
            colBellek.Name = "colBellek";
            colBellek.HeaderText = "Bellek Kullanimi";
            colBellek.DataPropertyName = "BellekKullanimi";
            colBellek.SortMode = DataGridViewColumnSortMode.Programmatic;

            DataGridViewTextBoxColumn colPencere = new DataGridViewTextBoxColumn();
            colPencere.Name = "colPencere";
            colPencere.HeaderText = "Pencere Basligi";
            colPencere.DataPropertyName = "PencereBasligi";
            colPencere.SortMode = DataGridViewColumnSortMode.Programmatic;

            dgvSurecler.Columns.Add(colSurecAdi);
            dgvSurecler.Columns.Add(colPid);
            dgvSurecler.Columns.Add(colBellek);
            dgvSurecler.Columns.Add(colPencere);

            dgvSurecler.ColumnHeaderMouseClick -= dgvSurecler_ColumnHeaderMouseClick;
            dgvSurecler.ColumnHeaderMouseClick += dgvSurecler_ColumnHeaderMouseClick;
        }

        
        
          private async void VerileriYenile()
        {
            CpuBilgisiniGuncelle();
            RamBilgisiniGuncelle();
            DiskBilgisiniGuncelle();
            AgBilgisiniGuncelle();
            UptimeBilgisiniGuncelle();

            await SurecleriGuncelleAsync();

            lblSonGuncelleme.Text = "Son guncelleme: " + DateTime.Now.ToString("HH:mm:ss");
        }

        
        private void CpuBilgisiniGuncelle()
        {
            try
            {
                float cpuDegeri = cpuCounter.NextValue();

                if (cpuDegeri < 0)
                    cpuDegeri = 0;

                if (cpuDegeri > 100)
                    cpuDegeri = 100;

                int cpuYuzde = (int)Math.Round(cpuDegeri);

                lblCpuDeger.Text = cpuYuzde + "%";
                prgCpu.Value = cpuYuzde;
            }
            catch
            {
                lblCpuDeger.Text = "N/A";
                prgCpu.Value = 0;
            }
        }
        private void RamBilgisiniGuncelle()
        {
            try
            {
                Microsoft.VisualBasic.Devices.ComputerInfo bilgisayar = new Microsoft.VisualBasic.Devices.ComputerInfo();

                ulong toplam = bilgisayar.TotalPhysicalMemory;
                ulong bos = bilgisayar.AvailablePhysicalMemory;
                ulong kullanilan = toplam - bos;

                double oran = toplam == 0 ? 0 : (double)kullanilan / toplam * 100;
                int yuzde = (int)Math.Round(oran);

                double kullanilanGb = kullanilan / 1024.0 / 1024.0 / 1024.0;
                double toplamGb = toplam / 1024.0 / 1024.0 / 1024.0;

                lblRamDeger.Text = yuzde + "%";
                lblRamAltBilgi.Text = $"{kullanilanGb:0.0} GB / {toplamGb:0.0} GB";
                prgRam.Value = Math.Min(100, Math.Max(0, yuzde));
            }
            catch
            {
                lblRamDeger.Text = "N/A";
                lblRamAltBilgi.Text = "-";
                prgRam.Value = 0;
            }
        }
        private void DiskBilgisiniGuncelle()
        {
            try
            {
                DriveInfo sistemDisk = DriveInfo.GetDrives()
                    .FirstOrDefault(d => d.IsReady && d.Name.StartsWith("C", StringComparison.OrdinalIgnoreCase));

                if (sistemDisk == null)
                {
                    lblDiskDeger.Text = "N/A";
                    lblDiskAltBilgi.Text = "-";
                    prgDisk.Value = 0;
                    return;
                }

                long toplam = sistemDisk.TotalSize;
                long bos = sistemDisk.TotalFreeSpace;
                long kullanilan = toplam - bos;

                double oran = toplam == 0 ? 0 : (double)kullanilan / toplam * 100;
                int yuzde = (int)Math.Round(oran);

                double kullanilanGb = kullanilan / 1024.0 / 1024.0 / 1024.0;
                double toplamGb = toplam / 1024.0 / 1024.0 / 1024.0;

                lblDiskDeger.Text = yuzde + "%";
                lblDiskAltBilgi.Text = $"{kullanilanGb:0.0} GB / {toplamGb:0.0} GB";
                prgDisk.Value = Math.Min(100, Math.Max(0, yuzde));
            }
            catch
            {
                lblDiskDeger.Text = "N/A";
                lblDiskAltBilgi.Text = "-";
                prgDisk.Value = 0;
            }
        }
        private void AgBilgisiniGuncelle()
        {
            try
            {
                bool baglantiVar = NetworkInterface.GetIsNetworkAvailable();

                if (!baglantiVar)
                {
                    lblAgDeger.Text = "Baglanti yok";
                    prgAg.Value = 0;
                    return;
                }

                NetworkInterface aktifAg = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(n =>
                        n.OperationalStatus == OperationalStatus.Up &&
                        n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                if (aktifAg == null)
                {
                    lblAgDeger.Text = "Hazir";
                    prgAg.Value = 25;
                    return;
                }

                lblAgDeger.Text = aktifAg.NetworkInterfaceType.ToString();
                prgAg.Value = 100;
            }
            catch
            {
                lblAgDeger.Text = "N/A";
                prgAg.Value = 0;
            }
        }
        private void UptimeBilgisiniGuncelle()
        {
            try
            {
                TimeSpan uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);

                lblUptimeDeger.Text = $"{(int)uptime.TotalHours:00}:{uptime.Minutes:00}:{uptime.Seconds:00}";
                prgUptime.Value = Math.Min(100, uptime.Seconds * 100 / 59);
            }
            catch
            {
                lblUptimeDeger.Text = "N/A";
                prgUptime.Value = 0;
            }
        }
        private async Task SurecleriGuncelleAsync()
        {
            List<SurecBilgisi> yeniSurecler = await Task.Run(() =>
            {
                List<SurecBilgisi> liste = new List<SurecBilgisi>();

                Process[] processler = Process.GetProcesses();

                foreach (Process process in processler)
                {
                    try
                    {
                        double bellekMb = process.WorkingSet64 / 1024.0 / 1024.0;

                        SurecBilgisi bilgi = new SurecBilgisi()
                        {
                            SurecAdi = process.ProcessName,
                            PID = process.Id,
                            BellekKullanimi = bellekMb.ToString("0.0") + " MB",
                            PencereBasligi = "-"

                        };

                        liste.Add(bilgi);
                    }
                    catch
                    {
                    }
                }

                return liste;
            });

            surecler = yeniSurecler;
            SurecleriListele();
        }


        private void btnYenile_Click(object sender, EventArgs e)
        {
            VerileriYenile();
        }

        private void chkOtomatikYenile_CheckedChanged(object sender, EventArgs e)
        {
            timerYenile.Enabled = chkOtomatikYenile.Checked;
            lblDurum.Text = chkOtomatikYenile.Checked ? "Izleme aktif" : "Otomatik yenileme kapali";
        }

        private async void timerYenile_Tick(object sender, EventArgs e)
        {
            if (!ilkYuklemeTamamlandi)
                return;

            CpuBilgisiniGuncelle();
            RamBilgisiniGuncelle();
            DiskBilgisiniGuncelle();
            AgBilgisiniGuncelle();
            UptimeBilgisiniGuncelle();

            surecYenilemeSayaci++;

            if (surecYenilemeSayaci >= 3)
            {
                surecYenilemeSayaci = 0;
                await SurecleriGuncelleAsync();
            }

            lblSonGuncelleme.Text = "Son guncelleme: " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void txtSurecAra_TextChanged(object sender, EventArgs e)
        {
            SurecleriListele();
        }
        private void SurecleriListele()
        {
            string arama = txtSurecAra.Text.Trim().ToLower();

            List<SurecBilgisi> filtreliListe = surecler
                .Where(s =>
                    string.IsNullOrWhiteSpace(arama) ||
                    s.SurecAdi.ToLower().Contains(arama) ||
                    s.PencereBasligi.ToLower().Contains(arama))
                .ToList();

            switch (siralamaKolonu)
            {
                case "colSurecAdi":
                    filtreliListe = siralamaArtan
                        ? filtreliListe.OrderBy(s => s.SurecAdi).ToList()
                        : filtreliListe.OrderByDescending(s => s.SurecAdi).ToList();
                    break;

                case "colPid":
                    filtreliListe = siralamaArtan
                        ? filtreliListe.OrderBy(s => s.PID).ToList()
                        : filtreliListe.OrderByDescending(s => s.PID).ToList();
                    break;

                case "colBellek":
                    filtreliListe = siralamaArtan
                        ? filtreliListe.OrderBy(s => BellekMbDonustur(s.BellekKullanimi)).ToList()
                        : filtreliListe.OrderByDescending(s => BellekMbDonustur(s.BellekKullanimi)).ToList();
                    break;

                case "colPencere":
                    filtreliListe = siralamaArtan
                        ? filtreliListe.OrderBy(s => s.PencereBasligi).ToList()
                        : filtreliListe.OrderByDescending(s => s.PencereBasligi).ToList();
                    break;
            }



            dgvSurecler.DataSource = null;
            dgvSurecler.DataSource = filtreliListe;

            lblDurum.Text = $"Izleme aktif - {filtreliListe.Count} surec";
            foreach (DataGridViewColumn column in dgvSurecler.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            if (dgvSurecler.Columns.Contains("colSurecAdi") && siralamaKolonu == "colSurecAdi")
                dgvSurecler.Columns["colSurecAdi"].HeaderCell.SortGlyphDirection = siralamaArtan ? SortOrder.Ascending : SortOrder.Descending;

            if (dgvSurecler.Columns.Contains("colPid") && siralamaKolonu == "colPid")
                dgvSurecler.Columns["colPid"].HeaderCell.SortGlyphDirection = siralamaArtan ? SortOrder.Ascending : SortOrder.Descending;

            if (dgvSurecler.Columns.Contains("colBellek") && siralamaKolonu == "colBellek")
                dgvSurecler.Columns["colBellek"].HeaderCell.SortGlyphDirection = siralamaArtan ? SortOrder.Ascending : SortOrder.Descending;

            if (dgvSurecler.Columns.Contains("colPencere") && siralamaKolonu == "colPencere")
                dgvSurecler.Columns["colPencere"].HeaderCell.SortGlyphDirection = siralamaArtan ? SortOrder.Ascending : SortOrder.Descending;


        }

        private async void Form1_Shown(object sender, EventArgs e)
        {
            lblDurum.Text = "Arayuz hazirlaniyor...";
            await Task.Delay(200);

            CpuBilgisiniGuncelle();
            RamBilgisiniGuncelle();
            DiskBilgisiniGuncelle();
            AgBilgisiniGuncelle();
            UptimeBilgisiniGuncelle();

            lblSonGuncelleme.Text = "Son guncelleme: " + DateTime.Now.ToString("HH:mm:ss");
            lblDurum.Text = "Izleme aktif";

            ilkYuklemeTamamlandi = true;
            timerYenile.Start();
        }

        private void dgvSurecler_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string kolonAdi = dgvSurecler.Columns[e.ColumnIndex].Name;

            if (siralamaKolonu == kolonAdi)
            {
                siralamaArtan = !siralamaArtan;
            }
            else
            {
                siralamaKolonu = kolonAdi;
                siralamaArtan = true;
            }

            SurecleriListele();
        }
        private double BellekMbDonustur(string bellekMetni)
        {
            string temiz = bellekMetni.Replace(" MB", "").Replace(",", ".");

            double.TryParse(
                temiz,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double sonuc);

            return sonuc;
        }
    }
}

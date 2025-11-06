using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace UretimTakipWinForms
{
    public partial class Form1 : Form
    {
        private readonly string BASE_URL = "https://uretim-backend-1.onrender.com";
        private HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();

            // Combobox default değerler
            comboBox1.Items.Add(" İş Emri Seçiniz...");
            comboBox5.Items.Add("Stok Kodu Seçiniz...");
            comboBox2.Items.Add(" Operasyon Seçiniz...");
            comboBox3.Items.Add("Operator Seçiniz...");
            comboBox4.Items.Add("Duruş Sebebi Seçiniz...");

            comboBox1.Items.AddRange(new string[] { "001", "002" });
            comboBox5.Items.AddRange(new string[] { "Mamül01", "Mamül02", "Mamül03" });
            comboBox2.Items.AddRange(new string[] { "Op1", "Op2" });
            comboBox3.Items.AddRange(new string[] { "Ali", "Ayşe" });
            comboBox4.Items.AddRange(new string[] { "Arıza", "Malzeme", "Bakım" });

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            comboBox4.SelectedIndex = 0;
            comboBox5.SelectedIndex = 0;
            foreach (DataGridViewColumn col in dgDetay.Columns)
            {
                col.Width = 70; // ya da istediğin değer
            }
            // DataGridView
            dgDetay.AutoGenerateColumns = false;
            dgDetay.Columns.Clear();

            dgDetay.Columns.Add("IsEmriNo", "İş Emri No");
            dgDetay.Columns.Add("StokKod", "Stok Kodu");
            dgDetay.Columns.Add("Operasyon", "Operasyon");
            dgDetay.Columns.Add("Operator", "Operator");
            dgDetay.Columns.Add("BaslamaZamani", "Başlama Zamanı");
            dgDetay.Columns.Add("BitisZamani", "Bitiş Zamanı");
            dgDetay.Columns.Add("PlanMiktar", "Plan Miktar");
            dgDetay.Columns.Add("FireMiktar", "Fire Miktar");
            dgDetay.Columns.Add("GercekUretim", "Gerçek Üretim");
            dgDetay.Columns.Add("DurusSureleri", "Duruş Süreleri");
            dgDetay.Columns.Add("ToplamCalisma", "Toplam Çalışma Süresi (dk)");
            dgDetay.Columns[0].Width = 70; // 1. kolon
            dgDetay.Columns[2].Width = 70; // 2. kolon
            dgDetay.Columns[3].Width = 70;
            dgDetay.Columns[6].Width = 70;
            dgDetay.Columns[7].Width = 70;
            dgDetay.Columns[8].Width = 70;
            dgDetay.Columns[9].Width = 70;
            dgDetay.Columns[10].Width = 70;
           
           

            // Sil Butonu
            DataGridViewButtonColumn btnSilCol = new DataGridViewButtonColumn();
            btnSilCol.HeaderText = "Sil";
            btnSilCol.Name = "btnSil";
            btnSilCol.Text = "Sil";
            btnSilCol.UseColumnTextForButtonValue = true;
            dgDetay.Columns.Add(btnSilCol);

            // Bitiş Butonu
            DataGridViewButtonColumn btnBitirCol = new DataGridViewButtonColumn();
            btnBitirCol.HeaderText = "Bitiş";
            btnBitirCol.Name = "btnBitir";
            btnBitirCol.Text = "Bitiş";
            btnBitirCol.UseColumnTextForButtonValue = true;
            dgDetay.Columns.Add(btnBitirCol);

            dgDetay.CellClick += DgDetay_CellClick;

            LoadDetaylar();
        }

        private async void DgDetay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgDetay.Rows[e.RowIndex];
            var id = row.Tag?.ToString();
            if (id == null) return;

            // Sil Butonu
            if (e.ColumnIndex == dgDetay.Columns["btnSil"].Index)
            {
                var confirm = MessageBox.Show("Seçili kaydı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo);
                if (confirm != DialogResult.Yes) return;

                var payload = new { id };
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var res = await client.PostAsync($"{BASE_URL}/sil", content);
                if (res.IsSuccessStatusCode) await LoadDetaylar();
            }

            // Bitiş Butonu
            if (e.ColumnIndex == dgDetay.Columns["btnBitir"].Index)
            {
                var payload = new { id };
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var res = await client.PostAsync($"{BASE_URL}/uretimgiris", content);
                if (res.IsSuccessStatusCode) await LoadDetaylar();
            }
        }

        private async System.Threading.Tasks.Task LoadDetaylar()
        {
            try
            {
                var res = await client.GetStringAsync($"{BASE_URL}/uretimDetaylari");
                var detaylar = JsonConvert.DeserializeObject<List<UretimDetay>>(res);

                dgDetay.Rows.Clear();
                foreach (var d in detaylar)
                {
                    DateTime baslama = DateTime.Parse(d.BaslamaZamani).ToLocalTime();
                    DateTime bitis = string.IsNullOrEmpty(d.BitisZamani) ? baslama : DateTime.Parse(d.BitisZamani).ToLocalTime();
                    int gercekUretim = d.PlanMiktar - d.FireMiktar;
                    int toplamCalisma = (int)Math.Max(0, (d.BitisZamani != null ? (DateTime.Parse(d.BitisZamani) - DateTime.Parse(d.BaslamaZamani)).TotalMinutes : 0) - d.DurusSureleri);
                    //int toplamCalisma = (int)Math.Max(0, (bitis - baslama).TotalMinutes - d.DurusSureleri);
                    int rowIndex = dgDetay.Rows.Add(
                        d.IsEmriNo,
                        d.StokKod,
                        d.Operasyon,
                        d.Operator,
                       baslama.ToString("dd.MM.yyyy HH:mm:ss"), // local time format
    d.BitisZamani != null ? bitis.ToString("dd.MM.yyyy HH:mm:ss") : "-",
                        d.PlanMiktar,
                        d.FireMiktar,
                        gercekUretim,
                        d.DurusSureleri,
                        toplamCalisma
                    );

                    dgDetay.Rows[rowIndex].Tag = d.id; // id’yi Row.Tag’a koy
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekilemedi: " + ex.Message);
            }
        }

        private async void btnBaslat_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir İş Emri seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBox5.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir Stok Kodu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBox2.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir Operasyon seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBox3.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir Operator seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Lütfen Planlanan Miktar giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
           
           
            var payload = new
            {
                IsEmriNo = comboBox1.SelectedItem.ToString(),
                StokKod = comboBox5.SelectedItem.ToString(),
                Operasyon = comboBox2.SelectedItem.ToString(),
                Operator = comboBox3.SelectedItem.ToString(),
                PlanMiktar = textBox1.Text,
                DurusSureleri = textBox3.Text,
                FireMiktar = textBox4.Text
            };

            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var res = await client.PostAsync($"{BASE_URL}/baslat", content);
            if (res.IsSuccessStatusCode)
            {
                await LoadDetaylar();
                textBox1.Text = textBox3.Text = textBox4.Text = "";
                MessageBox.Show($"İş Emri '{comboBox1.SelectedItem}' başarıyla başlatıldı!",
                           "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("İş Emri başlatılamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadDetaylar();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgDetay.Rows.Count == 0)
                {
                    MessageBox.Show("Tabloda veri yok!");
                    return;
                }

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("ÜretimDetayları");

                    // Sütun başlıkları
                    for (int i = 0; i < dgDetay.Columns.Count - 2; i++) // Sil ve Bitiş sütunlarını çıkart
                        ws.Cell(1, i + 1).Value = dgDetay.Columns[i].HeaderText;

                    // Veriler
                    for (int i = 0; i < dgDetay.Rows.Count; i++)
                        for (int j = 0; j < dgDetay.Columns.Count - 2; j++)
                            ws.Cell(i + 2, j + 1).Value = dgDetay.Rows[i].Cells[j].Value?.ToString();

                    using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Dosyası|*.xlsx", FileName = "UretimDetaylari.xlsx" })
                    {
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            wb.SaveAs(sfd.FileName);
                            MessageBox.Show("Excel dosyası kaydedildi!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }

    public class UretimDetay
    {
        public string id { get; set; }
        public string IsEmriNo { get; set; }
        public string StokKod { get; set; }
        public string Operasyon { get; set; }
        public string Operator { get; set; }
        public string BaslamaZamani { get; set; }
        public string BitisZamani { get; set; }
        public int PlanMiktar { get; set; }
        public int FireMiktar { get; set; }
        public int GercekUretim { get; set; }
        public int DurusSureleri { get; set; }
    }
}

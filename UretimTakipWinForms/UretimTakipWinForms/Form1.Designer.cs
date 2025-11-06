//namespace UretimTakipWinForms
//{
//    partial class Form1
//    {
//        private System.ComponentModel.IContainer components = null;
//        private System.Windows.Forms.DataGridView dgDetay;
//        private System.Windows.Forms.ComboBox comboBox1;
//        private System.Windows.Forms.ComboBox comboBox2;
//        private System.Windows.Forms.ComboBox comboBox3;
//        private System.Windows.Forms.ComboBox comboBox4;
//        private System.Windows.Forms.TextBox textBox1;
//        private System.Windows.Forms.TextBox textBox3;
//        private System.Windows.Forms.TextBox textBox4;
//        private System.Windows.Forms.Button btnBaslat;
//        private System.Windows.Forms.Button btnRefresh;
//        private System.Windows.Forms.Button btnExcel;
//        private System.Windows.Forms.GroupBox groupBox1;
//        private System.Windows.Forms.GroupBox groupBox2;
//        private System.Windows.Forms.Label label1;
//        private System.Windows.Forms.Label label2;
//        private System.Windows.Forms.Label label3;
//        private System.Windows.Forms.Label label4;
//        private System.Windows.Forms.Label label5;
//        private System.Windows.Forms.Label label6;
//        private System.Windows.Forms.Label label7;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        private void InitializeComponent()
//        {
//            this.dgDetay = new System.Windows.Forms.DataGridView();
//            this.comboBox1 = new System.Windows.Forms.ComboBox();
//            this.comboBox2 = new System.Windows.Forms.ComboBox();
//            this.comboBox3 = new System.Windows.Forms.ComboBox();
//            this.comboBox4 = new System.Windows.Forms.ComboBox();
//            this.textBox1 = new System.Windows.Forms.TextBox();
//            this.textBox3 = new System.Windows.Forms.TextBox();
//            this.textBox4 = new System.Windows.Forms.TextBox();
//            this.btnBaslat = new System.Windows.Forms.Button();
//            this.btnRefresh = new System.Windows.Forms.Button();
//            this.btnExcel = new System.Windows.Forms.Button();
//            this.groupBox1 = new System.Windows.Forms.GroupBox();
//            this.comboBox5 = new System.Windows.Forms.ComboBox();
//            this.label8 = new System.Windows.Forms.Label();
//            this.label1 = new System.Windows.Forms.Label();
//            this.label2 = new System.Windows.Forms.Label();
//            this.label3 = new System.Windows.Forms.Label();
//            this.label4 = new System.Windows.Forms.Label();
//            this.groupBox2 = new System.Windows.Forms.GroupBox();
//            this.label5 = new System.Windows.Forms.Label();
//            this.label6 = new System.Windows.Forms.Label();
//            this.label7 = new System.Windows.Forms.Label();
//            ((System.ComponentModel.ISupportInitialize)(this.dgDetay)).BeginInit();
//            this.groupBox1.SuspendLayout();
//            this.groupBox2.SuspendLayout();
//            this.SuspendLayout();
//            // 
//            // dgDetay
//            // 
//            this.dgDetay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            this.dgDetay.Location = new System.Drawing.Point(12, 223);
//            this.dgDetay.Name = "dgDetay";
//            this.dgDetay.RowHeadersWidth = 30;
//            this.dgDetay.RowTemplate.Height = 24;
//            this.dgDetay.Size = new System.Drawing.Size(1107, 227);
//            this.dgDetay.TabIndex = 0;
//            // 
//            // comboBox1
//            // 
//            this.comboBox1.Location = new System.Drawing.Point(145, 35);
//            this.comboBox1.Name = "comboBox1";
//            this.comboBox1.Size = new System.Drawing.Size(145, 21);
//            this.comboBox1.TabIndex = 4;
//            // 
//            // comboBox2
//            // 
//            this.comboBox2.Location = new System.Drawing.Point(145, 100);
//            this.comboBox2.Name = "comboBox2";
//            this.comboBox2.Size = new System.Drawing.Size(145, 21);
//            this.comboBox2.TabIndex = 5;
//            // 
//            // comboBox3
//            // 
//            this.comboBox3.Location = new System.Drawing.Point(145, 133);
//            this.comboBox3.Name = "comboBox3";
//            this.comboBox3.Size = new System.Drawing.Size(145, 21);
//            this.comboBox3.TabIndex = 6;
//            // 
//            // comboBox4
//            // 
//            this.comboBox4.Location = new System.Drawing.Point(145, 169);
//            this.comboBox4.Name = "comboBox4";
//            this.comboBox4.Size = new System.Drawing.Size(145, 21);
//            this.comboBox4.TabIndex = 7;
//            // 
//            // textBox1
//            // 
//            this.textBox1.Location = new System.Drawing.Point(140, 33);
//            this.textBox1.Name = "textBox1";
//            this.textBox1.Size = new System.Drawing.Size(60, 20);
//            this.textBox1.TabIndex = 3;
//            // 
//            // textBox3
//            // 
//            this.textBox3.Location = new System.Drawing.Point(140, 65);
//            this.textBox3.Name = "textBox3";
//            this.textBox3.Size = new System.Drawing.Size(60, 20);
//            this.textBox3.TabIndex = 4;
//            // 
//            // textBox4
//            // 
//            this.textBox4.Location = new System.Drawing.Point(140, 105);
//            this.textBox4.Name = "textBox4";
//            this.textBox4.Size = new System.Drawing.Size(60, 20);
//            this.textBox4.TabIndex = 5;
//            // 
//            // btnBaslat
//            // 
//            this.btnBaslat.Location = new System.Drawing.Point(633, 120);
//            this.btnBaslat.Name = "btnBaslat";
//            this.btnBaslat.Size = new System.Drawing.Size(101, 25);
//            this.btnBaslat.TabIndex = 3;
//            this.btnBaslat.Text = "Üretimi Başlat";
//            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
//            // 
//            // btnRefresh
//            // 
//            this.btnRefresh.Location = new System.Drawing.Point(644, 23);
//            this.btnRefresh.Name = "btnRefresh";
//            this.btnRefresh.Size = new System.Drawing.Size(75, 25);
//            this.btnRefresh.TabIndex = 4;
//            this.btnRefresh.Text = "Yenile";
//            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
//            // 
//            // btnExcel
//            // 
//            this.btnExcel.Location = new System.Drawing.Point(644, 71);
//            this.btnExcel.Name = "btnExcel";
//            this.btnExcel.Size = new System.Drawing.Size(75, 25);
//            this.btnExcel.TabIndex = 5;
//            this.btnExcel.Text = "Excel Aktar";
//            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
//            // 
//            // groupBox1
//            // 
//            this.groupBox1.Controls.Add(this.comboBox5);
//            this.groupBox1.Controls.Add(this.label8);
//            this.groupBox1.Controls.Add(this.label1);
//            this.groupBox1.Controls.Add(this.label2);
//            this.groupBox1.Controls.Add(this.label3);
//            this.groupBox1.Controls.Add(this.label4);
//            this.groupBox1.Controls.Add(this.comboBox1);
//            this.groupBox1.Controls.Add(this.comboBox2);
//            this.groupBox1.Controls.Add(this.comboBox3);
//            this.groupBox1.Controls.Add(this.comboBox4);
//            this.groupBox1.Location = new System.Drawing.Point(12, 12);
//            this.groupBox1.Name = "groupBox1";
//            this.groupBox1.Size = new System.Drawing.Size(309, 205);
//            this.groupBox1.TabIndex = 1;
//            this.groupBox1.TabStop = false;
//            this.groupBox1.Text = "Üretim Giriş";
//            // 
//            // comboBox5
//            // 
//            this.comboBox5.Location = new System.Drawing.Point(145, 70);
//            this.comboBox5.Name = "comboBox5";
//            this.comboBox5.Size = new System.Drawing.Size(145, 21);
//            this.comboBox5.TabIndex = 9;
//            // 
//            // label8
//            // 
//            this.label8.Location = new System.Drawing.Point(20, 65);
//            this.label8.Name = "label8";
//            this.label8.Size = new System.Drawing.Size(100, 23);
//            this.label8.TabIndex = 8;
//            this.label8.Text = "Stok Kodu:";
//            // 
//            // label1
//            // 
//            this.label1.Location = new System.Drawing.Point(20, 38);
//            this.label1.Name = "label1";
//            this.label1.Size = new System.Drawing.Size(100, 23);
//            this.label1.TabIndex = 0;
//            this.label1.Text = "İş Emri:";
//            // 
//            // label2
//            // 
//            this.label2.Location = new System.Drawing.Point(20, 100);
//            this.label2.Name = "label2";
//            this.label2.Size = new System.Drawing.Size(100, 23);
//            this.label2.TabIndex = 1;
//            this.label2.Text = "Operasyon:";
//            // 
//            // label3
//            // 
//            this.label3.Location = new System.Drawing.Point(20, 133);
//            this.label3.Name = "label3";
//            this.label3.Size = new System.Drawing.Size(100, 23);
//            this.label3.TabIndex = 2;
//            this.label3.Text = "Operatör:";
//            // 
//            // label4
//            // 
//            this.label4.Location = new System.Drawing.Point(20, 169);
//            this.label4.Name = "label4";
//            this.label4.Size = new System.Drawing.Size(100, 23);
//            this.label4.TabIndex = 3;
//            this.label4.Text = "Duruş Bildir:";
//            // 
//            // groupBox2
//            // 
//            this.groupBox2.Controls.Add(this.label5);
//            this.groupBox2.Controls.Add(this.label6);
//            this.groupBox2.Controls.Add(this.label7);
//            this.groupBox2.Controls.Add(this.textBox1);
//            this.groupBox2.Controls.Add(this.textBox3);
//            this.groupBox2.Controls.Add(this.textBox4);
//            this.groupBox2.Location = new System.Drawing.Point(366, 12);
//            this.groupBox2.Name = "groupBox2";
//            this.groupBox2.Size = new System.Drawing.Size(228, 155);
//            this.groupBox2.TabIndex = 2;
//            this.groupBox2.TabStop = false;
//            this.groupBox2.Text = "Miktar / Duruş";
//            // 
//            // label5
//            // 
//            this.label5.Location = new System.Drawing.Point(18, 33);
//            this.label5.Name = "label5";
//            this.label5.Size = new System.Drawing.Size(100, 23);
//            this.label5.TabIndex = 0;
//            this.label5.Text = "Planlanan Miktar:";
//            // 
//            // label6
//            // 
//            this.label6.Location = new System.Drawing.Point(18, 68);
//            this.label6.Name = "label6";
//            this.label6.Size = new System.Drawing.Size(100, 23);
//            this.label6.TabIndex = 1;
//            this.label6.Text = "Duruş Süresi(dk):";
//            // 
//            // label7
//            // 
//            this.label7.Location = new System.Drawing.Point(18, 108);
//            this.label7.Name = "label7";
//            this.label7.Size = new System.Drawing.Size(84, 23);
//            this.label7.TabIndex = 2;
//            this.label7.Text = "Fire Miktar:";
//            // 
//            // Form1
//            // 
//            this.ClientSize = new System.Drawing.Size(1131, 470);
//            this.Controls.Add(this.dgDetay);
//            this.Controls.Add(this.groupBox1);
//            this.Controls.Add(this.groupBox2);
//            this.Controls.Add(this.btnBaslat);
//            this.Controls.Add(this.btnRefresh);
//            this.Controls.Add(this.btnExcel);
//            this.Name = "Form1";
//            this.Text = "Üretim Takip";
//            ((System.ComponentModel.ISupportInitialize)(this.dgDetay)).EndInit();
//            this.groupBox1.ResumeLayout(false);
//            this.groupBox2.ResumeLayout(false);
//            this.groupBox2.PerformLayout();
//            this.ResumeLayout(false);

//        }

//        private System.Windows.Forms.ComboBox comboBox5;
//        private System.Windows.Forms.Label label8;
//    }
//}
// Form1.Designer.cs
namespace UretimTakipWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgDetay;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.ComboBox comboBox4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ComboBox comboBox5;
        private System.Windows.Forms.Label label8;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgDetay = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.comboBox4 = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.comboBox5 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetay)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgDetay
            // 
            this.dgDetay.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgDetay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDetay.GridColor = System.Drawing.Color.LightGray;
            this.dgDetay.Location = new System.Drawing.Point(12, 223);
            this.dgDetay.Name = "dgDetay";
            this.dgDetay.RowHeadersWidth = 30;
            this.dgDetay.RowTemplate.Height = 24;
            this.dgDetay.Size = new System.Drawing.Size(1107, 227);
            this.dgDetay.TabIndex = 0;
            // 
            // comboBox1
            // 
            this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBox1.Location = new System.Drawing.Point(145, 35);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(145, 23);
            this.comboBox1.TabIndex = 4;
            // 
            // comboBox2
            // 
            this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBox2.Location = new System.Drawing.Point(145, 100);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(145, 23);
            this.comboBox2.TabIndex = 5;
            // 
            // comboBox3
            // 
            this.comboBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBox3.Location = new System.Drawing.Point(145, 133);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(145, 23);
            this.comboBox3.TabIndex = 6;
            // 
            // comboBox4
            // 
            this.comboBox4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBox4.Location = new System.Drawing.Point(145, 169);
            this.comboBox4.Name = "comboBox4";
            this.comboBox4.Size = new System.Drawing.Size(145, 23);
            this.comboBox4.TabIndex = 7;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Location = new System.Drawing.Point(140, 33);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(60, 23);
            this.textBox1.TabIndex = 3;
            // 
            // textBox3
            // 
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox3.Location = new System.Drawing.Point(140, 65);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(60, 23);
            this.textBox3.TabIndex = 4;
            // 
            // textBox4
            // 
            this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox4.Location = new System.Drawing.Point(140, 105);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(60, 23);
            this.textBox4.TabIndex = 5;
            // 
            // btnBaslat
            // 
            this.btnBaslat.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnBaslat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBaslat.ForeColor = System.Drawing.Color.Black;
            this.btnBaslat.Location = new System.Drawing.Point(633, 120);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(101, 35);
            this.btnBaslat.TabIndex = 3;
            this.btnBaslat.Text = "Üretimi Başlat";
            this.btnBaslat.UseVisualStyleBackColor = false;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnRefresh.ForeColor = System.Drawing.Color.Black;
            this.btnRefresh.Location = new System.Drawing.Point(633, 23);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(101, 30);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExcel.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnExcel.ForeColor = System.Drawing.Color.Black;
            this.btnExcel.Location = new System.Drawing.Point(633, 71);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(101, 32);
            this.btnExcel.TabIndex = 5;
            this.btnExcel.Text = "Excel Aktar";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.comboBox5);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.comboBox2);
            this.groupBox1.Controls.Add(this.comboBox3);
            this.groupBox1.Controls.Add(this.comboBox4);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(309, 205);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Üretim Giriş";
            // 
            // comboBox5
            // 
            this.comboBox5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBox5.Location = new System.Drawing.Point(145, 70);
            this.comboBox5.Name = "comboBox5";
            this.comboBox5.Size = new System.Drawing.Size(145, 23);
            this.comboBox5.TabIndex = 9;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(20, 65);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 23);
            this.label8.TabIndex = 8;
            this.label8.Text = "Stok Kodu:";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "İş Emri:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Operasyon:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Operatör:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "Duruş Bildir:";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.textBox1);
            this.groupBox2.Controls.Add(this.textBox3);
            this.groupBox2.Controls.Add(this.textBox4);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.groupBox2.Location = new System.Drawing.Point(366, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(228, 155);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Miktar / Duruş";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(18, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.TabIndex = 0;
            this.label5.Text = "Planlanan Miktar:";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(18, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 23);
            this.label6.TabIndex = 1;
            this.label6.Text = "Duruş Süresi(dk):";
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(18, 108);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 23);
            this.label7.TabIndex = 2;
            this.label7.Text = "Fire Miktar:";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 448);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1131, 22);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(1116, 17);
            this.toolStripStatusLabel1.Spring = true;
            this.toolStripStatusLabel1.Text = "© 2025 Aytaç Çamurlu - Üretim Takip Sistemi - Web / Mobil / Masaüstü Entegrasyonu" +
    "";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1131, 470);
            this.Controls.Add(this.dgDetay);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Form1";
            this.Text = "Üretim Takip";
            ((System.ComponentModel.ISupportInitialize)(this.dgDetay)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}


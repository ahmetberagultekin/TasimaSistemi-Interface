using System;
using System.Windows.Forms;
using TasimaSistemi.Lib;

namespace TasimaSistemi.UI
{
    public partial class Form1 : Form
    {
       
        private ITasimaAraci arac;

        public Form1()
        {
            InitializeComponent();
            cmbTur.Items.Add("Otobüs");
            cmbTur.Items.Add("Metro");
            cmbTur.SelectedIndex = 0;
        }

        private void btnOlustur_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGuzergah.Text))
            {
                MessageBox.Show("Güzergah numarası giriniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string guzergah = txtGuzergah.Text.Trim();
            int kapasite = (int)numKapasite.Value;

            if (cmbTur.SelectedItem.ToString() == "Otobüs")
                arac = new Otobus(guzergah, kapasite);
            else
                arac = new Metro(guzergah, kapasite);

            grpIslem.Enabled = true;
            lstLog.Items.Clear();
            lstLog.Items.Add(cmbTur.SelectedItem + " oluşturuldu. Güzergah: " +
                             arac.GuzergahNo + " | Kapasite: " + arac.Kapasite);
            DurumGuncelle();
        }

        private void btnYolcuAl_Click(object sender, EventArgs e)
        {
            string sonuc = arac.YolcuAl((int)numYolcu.Value);
            lstLog.Items.Add(sonuc);
            DurumGuncelle();
        }

        private void btnUcret_Click(object sender, EventArgs e)
        {
            string sonuc = arac.UcretTahsilEt((int)numYolcu.Value);
            lstLog.Items.Add(sonuc);
        }

        private void DurumGuncelle()
        {
            lblDurum.Text = "Güzergah " + arac.GuzergahNo + " | Doluluk: " +
                            arac.MevcutYolcu + " / " + arac.Kapasite;
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }
    }
}
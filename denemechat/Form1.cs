using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace denemechat
{
    public partial class Form1 : Form
    {
        private List<string> islemGecmisi = new List<string>();
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true; 
        }
        private void Form1_Load(object sender, EventArgs e)
        {

           
            this.Width = 360;
            lstGecmis.Visible = false;
            lblSonuc.Text = "= ";
            this.KeyPreview = true;
            txtGiris.Focus();
        }
        private void btnSayi_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtGiris.Text += btn.Text;
        }

        private void btnIslem_Click(object sender, EventArgs e)
        {

            Button btn = sender as Button;
            if (btn != null)
            {
                string islem = btn.Text; 
                txtGiris.Text += " " + islem + " ";
                txtGiris.SelectionStart = txtGiris.Text.Length; 
            }
        }
        private void btnEsittir_Click(object sender, EventArgs e)
        {
            HesaplaVeGoster();
        }
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtGiris.Text = "";
            lblSonuc.Text = "= ";
        }


        private void HesaplaVeGoster()
        {
            try
            {
                string giris = txtGiris.Text.Trim();
                giris = giris.Replace(',', '.');

                if (string.IsNullOrWhiteSpace(giris))
                {
                    lblSonuc.Text = "= ";
                    return;
                }

               
                string[] parcalar = giris.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string parca in parcalar)
                {
                    if (decimal.TryParse(parca, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal _))
                    {
                        continue; 
                    }
                }

                if (parcalar.Length == 1 && decimal.TryParse(parcalar[0], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal tekSayi))
                {
                    lblSonuc.Text = "= " + tekSayi.ToString();
                    return;
                }

                var table = new System.Data.DataTable();
                object sonuc = table.Compute(giris, "");

                lblSonuc.Text = "= " + Convert.ToDecimal(sonuc).ToString();
                islemGecmisi.Add($"{txtGiris.Text} = {lblSonuc.Text.Substring(2)}");
                lstGecmis.Items.Clear();
                lstGecmis.Items.AddRange(islemGecmisi.ToArray());
            }
            catch
            {
                lblSonuc.Text = "= Hatalı işlem";
            }
        }
        

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            
            if ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9 && !e.Shift) ||
                (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9))
            {
                string rakam = e.KeyCode >= Keys.NumPad0
                    ? (e.KeyCode - Keys.NumPad0).ToString()
                    : (e.KeyCode - Keys.D0).ToString();

                txtGiris.Text += rakam;
                txtGiris.SelectionStart = txtGiris.Text.Length;
                e.SuppressKeyPress = true;
            }

            else if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Subtract ||
                     e.KeyCode == Keys.Multiply || e.KeyCode == Keys.Divide)
            {
                string islem = "";
                switch (e.KeyCode)
                {
                    case Keys.Add: islem = "+"; break;
                    case Keys.Subtract: islem = "-"; break;
                    case Keys.Multiply: islem = "*"; break;
                    case Keys.Divide: islem = "/"; break;
                }

                if (!string.IsNullOrWhiteSpace(txtGiris.Text) && !txtGiris.Text.EndsWith(" "))
                {
                    txtGiris.Text += " " + islem + " ";
                    txtGiris.SelectionStart = txtGiris.Text.Length;
                }
                e.SuppressKeyPress = true;
            }

            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Oemplus)
            {
                HesaplaVeGoster();

                e.SuppressKeyPress = true;
            }

            else if (e.KeyCode == Keys.Escape)
            {
                txtGiris.Text = "";
                lblSonuc.Text = "= ";
                e.SuppressKeyPress = true;
            }
            
        }

        private void txtGiris_KeyPress(object sender, KeyPressEventArgs e)
        {  
            if (e.KeyChar == '-' && txtGiris.SelectionStart == 0 && !txtGiris.Text.StartsWith("-"))
            {
                return;
            }
            
            else if (e.KeyChar == '.' || e.KeyChar == ',')
            {
                txtGiris.Text += ',';
                txtGiris.SelectionStart = txtGiris.Text.Length;
                e.Handled = true;
            }
            
            else if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnVirgul_Click(object sender, EventArgs e)
        {
            txtGiris.Text += ",";
            txtGiris.SelectionStart = txtGiris.Text.Length;
        }

        private void btnGecmisiGoster_Click(object sender, EventArgs e)
        {
            if (lstGecmis.Visible)
            {
                lstGecmis.Visible = false;
                this.Width = 360;
                btnGecmisiGoster.Text = "Geçmişi Göster";
            }
            else
            {
                lstGecmis.Visible = true;
                this.Width = 650;
                btnGecmisiGoster.Text = "Geçmişi Gizle";
            }
        }

        private void lstGecmis_SelectedIndexChanged(object sender, EventArgs e)
        {
            islemGecmisi.Add($"{txtGiris.Text} = {lblSonuc.Text.Substring(2)}");
            lstGecmis.Items.Clear();
            lstGecmis.Items.AddRange(islemGecmisi.ToArray());
        }
    }
}

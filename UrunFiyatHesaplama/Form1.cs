using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunFiyatHesaplama
{
    public partial class Form1 : Form
    {
        float para;
        float sonFiyat = 0f;
        public Form1()
        {
            InitializeComponent();
        }
        public void chbChecked(object sender, EventArgs e)
        {
            if (float.TryParse(txtUrunFiyat.Text, out float result))
            {
                para = result;
                sonFiyat = para;
                if (cbKDV.Checked)
                {
                    sonFiyat *= 1.18f;
                }
                if (cbOTV.Checked)
                {
                    sonFiyat *= 1.15f;
                }
                if (cbOgrenciIndirim.Checked)
                {
                    sonFiyat *= .80f;
                }
                txtSonFiyat.Text = sonFiyat.ToString();
            }
            
        }

        private void txtUrunFiyat_TextChanged(object sender, EventArgs e)
        {
             chbChecked(sender, e); 
        }
    }
}

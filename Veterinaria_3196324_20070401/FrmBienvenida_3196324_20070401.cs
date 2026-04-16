using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Veterinaria_3196324_20070401
{
    public partial class FrmBienvenida_3196324_20070401 : Form
    {
        public FrmBienvenida_3196324_20070401()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var frm = new FrmRegistro_3196324_20070401();
            frm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmBienvenida_3196324_20070401_Load(object sender, EventArgs e)
        {

        }
    }
}

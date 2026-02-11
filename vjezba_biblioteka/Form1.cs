using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vjezba_biblioteka
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_Unsos_Click(object sender, EventArgs e)
        {
            FormUnos f = new FormUnos();
            f.ShowDialog();
        }

        private void btn_Prikaz_Click(object sender, EventArgs e)
        {
            FormPrikaz f = new FormPrikaz();
            f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormStatistika f = new FormStatistika();
            f.ShowDialog();
        }
    }
}

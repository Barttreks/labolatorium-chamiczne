using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BibliotekaKlas;

namespace WinForms
{
    public partial class Form1 : Form
    {
        private readonly BazaOdczynnikow _baza = new BazaOdczynnikow();

        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = _baza.PobierzWszystkie();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}

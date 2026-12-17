using System;
using System.Windows.Forms;
using BibliotekaKlas;

namespace WinForms
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnOblicz_Click(object sender, EventArgs e)
        {
            string tekstN = txtLiczbaMoli.Text.Trim().Replace(',', '.');
            string tekstV = txtObjetosc.Text.Trim().Replace(',', '.');

            double liczbaMoli;
            double objetosc;

            bool okN = double.TryParse(tekstN, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out liczbaMoli);
            bool okV = double.TryParse(tekstV, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out objetosc);

            if (!okN || !okV)
            {
                MessageBox.Show("Podaj poprawne liczby.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                KalkulatorStezenMolowych kalkulator = new KalkulatorStezenMolowych();
                double stezenie = kalkulator.ObliczStezenie(liczbaMoli, objetosc);
                lblWynik.Text = "Stężenie molowe: " + stezenie.ToString("0.####", System.Globalization.CultureInfo.CurrentCulture) + " mol/dm3";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
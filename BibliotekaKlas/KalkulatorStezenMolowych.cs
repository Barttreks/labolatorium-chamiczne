using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotekaKlas
{
    internal class KalkulatorStezenMolowych
    {
        // Obliczanie stężenia molowego
        public double ObliczStezenie(double liczbaMoli, double objetosc)
        {
            if (objetosc <= 0)
                throw new ArgumentException("Objętość musi być większa od zera.");

            if (liczbaMoli < 0)
                throw new ArgumentException("Liczba moli nie może być ujemna.");

            return liczbaMoli / objetosc;
        }

        // Obliczanie liczby moli
        public double ObliczLiczbeMoli(double stezenie, double objetosc)
        {
            if (stezenie < 0 || objetosc <= 0)
                throw new ArgumentException("Nieprawidłowe dane wejściowe.");

            return stezenie * objetosc;
        }

        // Obliczanie objętości
        public double ObliczObjetosc(double liczbaMoli, double stezenie)
        {
            if (liczbaMoli < 0 || stezenie <= 0)
                throw new ArgumentException("Nieprawidłowe dane wejściowe.");

            return liczbaMoli / stezenie;
        }
    }
}

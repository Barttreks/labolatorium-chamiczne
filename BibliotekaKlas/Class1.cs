using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace BibliotekaKlas
{
    public class Odczynnik
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public string Wzor { get; set; }
        public bool CzyPrzeterminowane { get; set; }
        public bool CzyZrace { get; set; }
    }

    public class BazaOdczynnikow
    {
        private readonly string _polaczenie;

        public BazaOdczynnikow()
        {
            string sciezka = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "odczynniki.db");
            _polaczenie = "Data Source=" + sciezka + ";Version=3;";

            Wykonaj(@"
                DROP TABLE IF EXISTS Odczynniki;
                CREATE TABLE Odczynniki (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nazwa TEXT,
                    Wzor TEXT,
                    CzyPrzeterminowane INTEGER,
                    CzyZrace INTEGER
                );");

            Dodaj("Kwas solny", "HCl", false, true);
            Dodaj("Chlorek sodu", "NaCl", true, false);
            Dodaj("Wodorotlenek sodu", "NaOH", false, true);
        }

        private void Wykonaj(string sql, params SQLiteParameter[] parametry)
        {
            using (var pol = new SQLiteConnection(_polaczenie))
            using (var cmd = new SQLiteCommand(sql, pol))
            {
                pol.Open();
                cmd.Parameters.AddRange(parametry);
                cmd.ExecuteNonQuery();
            }
        }

        public void Dodaj(string nazwa, string wzor, bool czyPrzeterminowane, bool czyZrace)
        {
            Wykonaj(
                "INSERT INTO Odczynniki (Nazwa, Wzor, CzyPrzeterminowane, CzyZrace) VALUES (@n, @w, @p, @z);",
                new SQLiteParameter("@n", nazwa),
                new SQLiteParameter("@w", wzor),
                new SQLiteParameter("@p", czyPrzeterminowane ? 1 : 0),
                new SQLiteParameter("@z", czyZrace ? 1 : 0)
            );
        }

        public List<Odczynnik> PobierzWszystkie()
        {
            var lista = new List<Odczynnik>();

            using (var pol = new SQLiteConnection(_polaczenie))
            using (var cmd = new SQLiteCommand("SELECT Id, Nazwa, Wzor, CzyPrzeterminowane, CzyZrace FROM Odczynniki;", pol))
            {
                pol.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new Odczynnik
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            Nazwa = r["Nazwa"].ToString(),
                            Wzor = r["Wzor"].ToString(),
                            CzyPrzeterminowane = Convert.ToInt32(r["CzyPrzeterminowane"]) == 1,
                            CzyZrace = Convert.ToInt32(r["CzyZrace"]) == 1
                        });
                    }
                }
            }

            return lista;
        }
    }
}
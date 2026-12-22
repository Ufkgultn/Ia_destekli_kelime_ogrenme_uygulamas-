using System;
using System.Collections.Generic;
using System.Linq;
using KelimeBot.Modeller;
using Microsoft.Data.Sqlite;

namespace KelimeBot.Veri
{
    /// <summary>
    /// IDepo arayüzünün SQLite kullanan gerçeklemesi (SOYUT SINIF + GENERIC).
    /// Ortak ekleme, silme ve okuma burada; tabloya özgü SQL alt sınıflarda yazılır.
    /// Değerler SQL metnine eklenmez, parametreyle gönderilir.
    /// </summary>
    public abstract class SqliteDepo<T> : IDepo<T> where T : VarlikTemeli
    {
        private List<T> _liste;

        protected abstract string Tablo { get; }

        /// <summary>Kayıt yoksa ekleyen, varsa güncelleyen SQL cümlesi.</summary>
        protected abstract string KaydetSql { get; }

        protected abstract void Doldur(SqliteParameterCollection p, T varlik);
        protected abstract T Olustur(SqliteDataReader satir);

        // Kayıtlar ilk kullanımda okunur; ekranlar hep aynı nesneler üzerinde çalışır
        private List<T> Liste { get { return _liste ?? (_liste = Oku()); } }

        public IList<T> Hepsi() { return Liste.ToList(); }

        public void Ekle(T varlik)
        {
            if (varlik == null) throw new ArgumentNullException("varlik");
            EkleHepsi(new[] { varlik });
        }

        public void EkleHepsi(IEnumerable<T> varliklar)
        {
            List<T> yeniler = varliklar.ToList();
            List<T> liste = Liste; // önce var olanlar okunur, yoksa yeniler iki kez listelenir
            Yaz(yeniler);
            liste.AddRange(yeniler);
        }

        public void Sil(T varlik)
        {
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = Veritabani.Komut(baglanti, null, "DELETE FROM " + Tablo + " WHERE Id = $Id"))
            {
                komut.Parameters.AddWithValue("$Id", varlik.Id);
                komut.ExecuteNonQuery();
            }
            Liste.RemoveAll(x => x.Id == varlik.Id);
        }

        /// <summary>Listedeki nesnelerde yapılan değişiklikleri veritabanına yazar.</summary>
        public void Kaydet() { Yaz(Liste); }

        private void Yaz(List<T> varliklar)
        {
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteTransaction islem = baglanti.BeginTransaction())
            {
                Yaz(varliklar, baglanti, islem);
                islem.Commit();
            }
        }

        internal void Yaz(List<T> varliklar, SqliteConnection baglanti, SqliteTransaction islem)
        {
            using (SqliteCommand komut = Veritabani.Komut(baglanti, islem, KaydetSql))
                foreach (T varlik in varliklar)
                {
                    komut.Parameters.Clear();
                    komut.Parameters.AddWithValue("$Id", varlik.Id);
                    komut.Parameters.AddWithValue("$OlusturmaTarihi", varlik.OlusturmaTarihi);
                    Doldur(komut.Parameters, varlik);
                    komut.ExecuteNonQuery();
                }
        }

        private List<T> Oku()
        {
            var sonuc = new List<T>();
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = Veritabani.Komut(baglanti, null, "SELECT * FROM " + Tablo + " ORDER BY rowid"))
            using (SqliteDataReader satir = komut.ExecuteReader())
                while (satir.Read()) sonuc.Add(Olustur(satir));
            return sonuc;
        }
    }
}

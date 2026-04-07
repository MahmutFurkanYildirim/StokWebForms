using System.Collections.Generic;
using System.Data.SqlClient;
using StokWebForms.Models;

namespace StokWebForms.Data
{
    public class UrunRepository
    {
        public List<Urun> GetAll()
        {
            var liste = new List<Urun>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT u.*, k.Ad AS KategoriAdi
                    FROM Urunler u
                    INNER JOIN Kategoriler k ON u.KategoriId = k.Id
                    ORDER BY u.Id", conn);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new Urun
                    {
                        Id = (int)reader["Id"],
                        Ad = reader["Ad"].ToString(),
                        KategoriId = (int)reader["KategoriId"],
                        KategoriAdi = reader["KategoriAdi"].ToString(),
                        Fiyat = (decimal)reader["Fiyat"],
                        StokMiktari = (int)reader["StokMiktari"],
                        EklenmeTarihi = (System.DateTime)reader["EklenmeTarihi"]
                    });
                }
            }

            return liste;
        }

        public void Add(Urun urun)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    INSERT INTO Urunler (Ad, KategoriId, Fiyat, StokMiktari)
                    VALUES (@Ad, @KategoriId, @Fiyat, @StokMiktari)", conn);

                cmd.Parameters.AddWithValue("@Ad", urun.Ad);
                cmd.Parameters.AddWithValue("@KategoriId", urun.KategoriId);
                cmd.Parameters.AddWithValue("@Fiyat", urun.Fiyat);
                cmd.Parameters.AddWithValue("@StokMiktari", urun.StokMiktari);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Urun urun)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    UPDATE Urunler
                    SET Ad=@Ad, KategoriId=@KategoriId, Fiyat=@Fiyat, StokMiktari=@StokMiktari
                    WHERE Id=@Id", conn);

                cmd.Parameters.AddWithValue("@Ad", urun.Ad);
                cmd.Parameters.AddWithValue("@KategoriId", urun.KategoriId);
                cmd.Parameters.AddWithValue("@Fiyat", urun.Fiyat);
                cmd.Parameters.AddWithValue("@StokMiktari", urun.StokMiktari);
                cmd.Parameters.AddWithValue("@Id", urun.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Urunler WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public int ToplamUrunSayisi()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Urunler", conn);
                return (int)cmd.ExecuteScalar();
            }
        }

        public List<Urun> EnDusukStoklu(int adet = 5)
        {
            var liste = new List<Urun>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT TOP (@Adet) u.*, k.Ad AS KategoriAdi
                    FROM Urunler u
                    INNER JOIN Kategoriler k ON u.KategoriId = k.Id
                    ORDER BY u.StokMiktari ASC", conn);
                cmd.Parameters.AddWithValue("@Adet", adet);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new Urun
                    {
                        Id = (int)reader["Id"],
                        Ad = reader["Ad"].ToString(),
                        KategoriAdi = reader["KategoriAdi"].ToString(),
                        StokMiktari = (int)reader["StokMiktari"],
                        Fiyat = (decimal)reader["Fiyat"],
                        EklenmeTarihi = (System.DateTime)reader["EklenmeTarihi"]
                    });
                }
            }
            return liste;
        }

        public List<dynamic> KategoriyeGoreUrunSayisi()
        {
            var liste = new List<dynamic>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    SELECT k.Ad, COUNT(u.Id) AS UrunSayisi
                    FROM Kategoriler k
                    LEFT JOIN Urunler u ON u.KategoriId = k.Id
                    GROUP BY k.Ad
                    ORDER BY UrunSayisi DESC", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new {
                        KategoriAdi = reader["Ad"].ToString(),
                        UrunSayisi = (int)reader["UrunSayisi"]
                    });
                }
            }
            return liste;
        }
    }
}
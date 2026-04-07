using StokWebForms.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace StokWebForms.Data
{
    public class KategoriRepository
    {
        public List<Kategori> GetAll()
        {
            var liste = new List<Kategori>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Kategoriler ORDER BY Id", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    liste.Add(new Kategori
                    {
                        Id = (int)reader["Id"],
                        Ad = reader["Ad"].ToString(),
                        Aciklama = reader["Aciklama"].ToString()
                    });
                }
            }

            return liste;
        }

        public int ToplamKategoriSayisi()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Kategoriler", conn);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Add(Kategori kategori)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Kategoriler (Ad, Aciklama) VALUES (@Ad, @Aciklama)", conn);
                cmd.Parameters.AddWithValue("@Ad", kategori.Ad);
                cmd.Parameters.AddWithValue("@Aciklama", kategori.Aciklama ?? "");
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Kategori kategori)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Kategoriler SET Ad=@Ad, Aciklama=@Aciklama WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Ad", kategori.Ad);
                cmd.Parameters.AddWithValue("@Aciklama", kategori.Aciklama ?? "");
                cmd.Parameters.AddWithValue("@Id", kategori.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Kategoriler WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public Kategori GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Kategoriler WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Kategori
                    {
                        Id = (int)reader["Id"],
                        Ad = reader["Ad"].ToString(),
                        Aciklama = reader["Aciklama"].ToString()
                    };
                }
                return null;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SQLite;
using sqlite_server.Models;
using System.IO;

namespace sqlite_server.Data
{
    public class DataRepo
    {
        static string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database.sqlite");
        static string connectionString = string.Format("Data Source={0};Version=3;", dbPath);

        public static List<User> GetUsers()
        {
            List<User> users = new List<User>();

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(connectionString))
                {
                    baglanti.Open();

                    SQLiteCommand komut = new SQLiteCommand("SELECT isim, yas, ID FROM Kisiler", baglanti);
                    using (SQLiteDataReader reader = komut.ExecuteReader())
                    {

                        while (reader.Read())
                            users.Add(new User
                            {
                                isim = reader[0].ToString(),
                                yas = (long)reader[1],
                                ID = (long)reader[2]
                            });
                    }

                    return users;
                }
            }

            catch
            {
                throw;
            }
        }

        public static User GetUserByID(long id)
        {
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(connectionString))
                {
                    baglanti.Open();

                    using (SQLiteCommand komut = new SQLiteCommand("SELECT isim, yas, ID FROM Kisiler WHERE ID=@id", baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", id);

                        using (SQLiteDataReader reader = komut.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User()
                                {
                                    isim = reader[0].ToString(),
                                    yas = (long)reader[1],
                                    ID = (long)reader[2]
                                };
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }
            }

            catch 
            {
                throw;
            }
        }

        public static User SearchByName(string s)
        {
            User user = new User();

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(connectionString))
                {
                    baglanti.Open();

                    using (SQLiteCommand komut = new SQLiteCommand("SELECT isim, yas, ID FROM Kisiler WHERE isim LIKE @s || '%'", baglanti))
                    {
                        komut.Parameters.AddWithValue("@s", s);

                        using (SQLiteDataReader reader = komut.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                return new User()
                                {
                                    isim = reader[0].ToString(),
                                    yas = (long)reader[1],
                                    ID = (long)reader[2]
                                };
                            }

                            else return null;
                        }
                    }
                }
            }

            catch
            {
                throw;
            }
        }

        public static bool AddUsers(User user)
        {
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(connectionString))
                {
                    baglanti.Open();

                    using (SQLiteCommand komut = new SQLiteCommand("INSERT INTO Kisiler (isim, yas) VALUES (@isim, @yas)", baglanti))
                    {
                        komut.Parameters.AddWithValue("@isim", user.isim);
                        komut.Parameters.AddWithValue("@yas", user.yas);
                        komut.ExecuteNonQuery();

                        return true;
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        public static List<User> GetAlphabetical()
        {
            List<User> users = new List<User>();

            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(connectionString))
                {
                    baglanti.Open();

                    SQLiteCommand komut = new SQLiteCommand("SELECT isim, yas, ID FROM Kisiler ORDER BY isim", baglanti);
                    using (SQLiteDataReader reader = komut.ExecuteReader())
                    {

                        while (reader.Read())
                            users.Add(new User
                            {
                                isim = reader[0].ToString(),
                                yas = (long)reader[1],
                                ID = (long)reader[2]
                            });
                    }

                    return users;
                }
            }

            catch
            {
                throw;
            }
        }

        public static bool Delete(long id)
        {
            try
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(connectionString))
                {
                    baglanti.Open();

                    try
                    {
                        using (SQLiteCommand komut = new SQLiteCommand("DELETE FROM Kisiler WHERE ID=@id", baglanti))
                        {
                            komut.Parameters.AddWithValue("@id", id);
                            komut.ExecuteNonQuery();

                            return true;
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }

            catch
            {
                throw;
            }
        }
    }
}
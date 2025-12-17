using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Diagnostics.Tracing;
using AdatB.Models;
using System.Security.Cryptography;

namespace AdatB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //AppendDbWithUser();

            DisplayAllUsers();

            Console.WriteLine("Adja meg melyik felhasználót szeretné szerkeszteni, melyik adatát és mi legyen az új adat pontos vesszővel elválasztva --> ");
            string[] inp = Console.ReadLine().Split(";");
            EditUser(int.Parse(inp[0]), inp[1], inp[2]);

            DisplayAllUsers();

            Console.WriteLine("Adja meg a törölni kívánt felhasználó Id-jét --> ");
            int deleteId = int.Parse(Console.ReadLine());
            DeleteUser(deleteId);

            DisplayAllUsers();


            void DeleteUser(int id)
            {
                MySqlConnection connection = new MySqlConnection();
                string connectionString = "SERVER = localhost; DATABASE = csharp_gyakorlo; UID = root; PASSWORD = ;";
                connection.ConnectionString = connectionString;
                connection.Open();

                string sql = $"DELETE FROM user WHERE Id = {id}";

                MySqlCommand cmd = new MySqlCommand(sql, connection);

                cmd.ExecuteNonQuery();

                connection.Close();
            }

            void EditUser(int id, string attrib, string newAttrib)
            {
                MySqlConnection connection = new MySqlConnection();
                string connectionString = "SERVER = localhost; DATABASE = csharp_gyakorlo; UID = root; PASSWORD = ;";
                connection.ConnectionString = connectionString;
                connection.Open();

                string sql = $"UPDATE user SET {attrib} = '{newAttrib}' WHERE Id = {id};";

                MySqlCommand cmd = new MySqlCommand(sql, connection);

                //cmd.Parameters.AddWithValue("@regiAttrib", attrib);
                //cmd.Parameters.AddWithValue("@ujAttrib", newAttrib);
                //cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();

                connection.Close();
            }

            void AppendDbWithUser()
            {
                MySqlConnection connection = new MySqlConnection();
                string connectionString = "SERVER = localhost; DATABASE = csharp_gyakorlo; UID = root; PASSWORD = ;";
                connection.ConnectionString = connectionString;
                connection.Open();

                int id = int.Parse(Console.ReadLine());
                string nev = Console.ReadLine();
                string loginNev = Console.ReadLine();
                int aktiv = int.Parse(Console.ReadLine());
                string salt = Console.ReadLine();
                string hash = Console.ReadLine();
                DateTime szulEv = DateTime.Parse(Console.ReadLine());

                string sql = "INSERT INTO `user`(`Id`, `Nev`, `LoginName`, `Aktiv`, `Salt`, `Hash`, `SzuletesiIdo`) " +
                             "VALUES (@id, @nev, @loginNev, @aktiv, @salt, @hash, @szuletesiIdo)";

                MySqlCommand cmd = new MySqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nev", nev);
                cmd.Parameters.AddWithValue("@loginNev", loginNev);
                cmd.Parameters.AddWithValue("@aktiv", aktiv);
                cmd.Parameters.AddWithValue("@salt", salt);
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@szuletesiIdo", szulEv);

                int sorokSzama = cmd.ExecuteNonQuery();

                //List<User> users = new List<User>();
                //MySqlDataReader reader = cmd.ExecuteReader();

                connection.Close();

                string valasz = sorokSzama > 0 ? "sikeres" : "sikertelen";
                Console.WriteLine(valasz);

            }

            // Összes felhasználót listázó eljárás
            void DisplayAllUsers()
            {
                MySqlConnection connection = new MySqlConnection();
                string connectionString = "SERVER = localhost; DATABASE = csharp_gyakorlo; UID = root; PASSWORD = ;";
                connection.ConnectionString = connectionString;
                connection.Open();

                string sql = "SELECT * FROM user";
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                List<User> users = new List<User>();
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    User user = new User(
                        id: reader.GetInt32("ID"),
                        name: reader.GetString("Nev"),
                        loginName: reader.GetString("LoginName"),
                        aktiv: reader.GetBoolean("Aktiv"),
                        salt: reader.GetString("Salt"),
                        hash: reader.GetString("Hash"),
                        szuletesiEv: reader.GetDateTime("SzuletesiIdo")
                        );

                    users.Add(user);
                }

                connection.Close();

                foreach (User user in users)
                {
                    Console.Write(user.Id + "|");
                    Console.Write(user.Name + "|");
                    Console.Write(user.LoginName + "|");
                    Console.Write(user.Aktiv + "|");
                    Console.Write(user.SzuletesiEv);
                    Console.WriteLine();
                }
            }

        }
    }
}

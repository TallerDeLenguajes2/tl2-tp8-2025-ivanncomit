using Microsoft.Data.Sqlite;
using TPTDL2.Models;
using TPTDL2.Interfaces;

namespace TPTDL2.Repositorys // Asegúrate que coincida con tu namespace
{
    public class UsuarioRepository : IUserRepository
    {
        private string connectionString = "Data Source=tienda.db";

        // Implementamos el método de la interfaz
        public Usuario GetUser(string username, string password)
        {
            Usuario user = null;
            string sql = "SELECT Id, Nombre, User, Pass, Rol FROM Usuarios WHERE User = @u AND Pass = @p";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@u", username);
                command.Parameters.AddWithValue("@p", password);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new Usuario();
                        user.Id = reader.GetInt32(0);
                        user.Nombre = reader.GetString(1);
                        user.User = reader.GetString(2);
                        user.Pass = reader.GetString(3);
                        user.Rol = reader.GetString(4);
                    }
                }
                connection.Close();
            }
            return user;
        }
    }
}
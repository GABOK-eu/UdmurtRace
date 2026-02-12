using lr3.Models;
using MySql.Data.MySqlClient;

namespace lr3.Repositories
{
    public class ClientRepository
    {
        private readonly MySqlConnection _connection;
        public ClientRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public bool Add(ClientModel client)
        {
            string query = "INSERT INTO clients (name,surname,patronymic,email,phone,address) VALUES (@name,@surname,@patronymic,@email, @phone, @address)";
            using (MySqlCommand cmd = new MySqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@name", client.Name);
                cmd.Parameters.AddWithValue("@surname", client.Surname);
                cmd.Parameters.AddWithValue("@patronymic", client.Patronymic);
                cmd.Parameters.AddWithValue("@email", client.Email);
                cmd.Parameters.AddWithValue("@phone", client.Phone);
                cmd.Parameters.AddWithValue("@address", client.Address);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Delete(int clientId)
        {
            string query = "DELETE FROM clients WHERE id = @id";
            using (MySqlCommand cmd = new MySqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@id", clientId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public ClientModel? Get(int clientId) {
            string query = "SELECT name,surname,patronymic,email,phone,address FROM clients WHERE id = @id";
            using (MySqlCommand cmd = new MySqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@id", clientId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ClientModel client = new ClientModel
                        {
                            Id = clientId,
                            Name = reader.GetString("name"),
                            Surname = reader.GetString("surname"),
                            Patronymic = reader.GetString("patronymic"),
                            Email = reader.GetString("email"),
                            Address = reader.GetString("address"),
                            Phone = reader.GetString("phone"),
                        };
                        return client;

                    }
                }
            }
            return null;

        }


        public List<ClientModel> GetAll()
        {
            List<ClientModel> clients = new List<ClientModel>();
            string query = "SELECT id,name,surname,patronymic,email,phone,address FROM clients";
            using (MySqlCommand cmd = new MySqlCommand(query, _connection))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    ClientModel client = new ClientModel
                    {
                        Id = reader.GetInt32("id"),
                        Name = reader.GetString("name"),
                        Surname = reader.GetString("surname"),
                        Patronymic = reader.GetString("patronymic"),
                        Email = reader.GetString("email"),
                        Phone = reader.GetString("phone"),
                        Address = reader.GetString("address"),

                    };
                    clients.Add(client);
                }

            }
            return clients;
        }
    }
}

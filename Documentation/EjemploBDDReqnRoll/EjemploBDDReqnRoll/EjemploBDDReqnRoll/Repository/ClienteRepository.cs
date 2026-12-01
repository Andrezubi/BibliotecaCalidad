using EjemploBDDReqnRoll.Models;
using System.Data;
using MySql.Data.MySqlClient;

namespace EjemploBDDReqnRoll.Repository
{
    public class ClienteRepository
    {
        private readonly string connectionString;

        public ClienteRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Create
        public short Insert(Cliente cliente)
        {
            using var connection = new MySqlConnection(connectionString);
            var query = @"INSERT INTO Cliente (ciNit, razonSocial)
                          VALUES (@ciNit, @razonSocial);
                           SELECT LAST_INSERT_ID();";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ciNit", cliente.CiNit);
            command.Parameters.AddWithValue("@razonSocial", cliente.RazonSocial);

            connection.Open();
            short nuevoId = Convert.ToInt16(command.ExecuteScalar());
            return nuevoId;
        }

        // Read
        public Cliente GetById(int id)
        {
            using var connection = new MySqlConnection(connectionString);
            var query = @"SELECT id, ciNit, razonSocial, estado, fechaRegistro, IFNULL(ultimaActualizacion,CURRENT_TIMESTAMP) AS ultimaActualizacion
                          FROM Cliente 
                          WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Cliente
                {
                    Id = (short)reader["id"],
                    CiNit = reader["ciNit"].ToString()!,
                    RazonSocial = reader["razonSocial"].ToString()!,
                    Estado = (sbyte)reader["estado"],
                    FechaRegistro = Convert.ToDateTime(reader["fechaRegistro"]),
                    UltimaActualizacion = Convert.ToDateTime(reader["ultimaActualizacion"])
                };
            }
            return null;
        }

        // Update
        public void Update(Cliente cliente)
        {
            using var connection = new MySqlConnection(connectionString);
            var query = @"UPDATE cliente SET
                            ciNit = @ciNit,
                            razonSocial = @razonSocial,
                            ultimaActualizacion = CURRENT_TIMESTAMP
                          WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ciNit", cliente.CiNit);
            command.Parameters.AddWithValue("@razonSocial", cliente.RazonSocial);
            command.Parameters.AddWithValue("@id", cliente.Id);

            connection.Open();
            command.ExecuteNonQuery();
        }

        //Select
        public DataTable Select()
        {
            using var connection = new MySqlConnection(connectionString);
            const string query = @"SELECT id, ciNit, razonSocial 
                                   FROM Cliente
                                   ORDER BY 3";
            using var command = new MySqlCommand(query, connection);
            using var adapter = new MySqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

    }
}

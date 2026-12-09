using System.Data;
using Microsoft.Data.SqlClient;
using ProvaAPI.Domain.Entities;
using ProvaAPI.Domain.Interfaces;

namespace ProvaAPI.Infra.Repositories
{
    public class ItemSqlRepository : IItemRepository
    {
        private readonly string _connectionString;

        public ItemSqlRepository(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            _connectionString = connectionString;
        }

        public void Add(Item item)
        {
            ArgumentNullException.ThrowIfNull(item);
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "INSERT INTO dbo.Items ([Name], [Description], [Value]) OUTPUT INSERTED.Id VALUES (@Name, @Description, @Value);",
                connection);
            AddParameters(command, item);
            connection.Open();
            item.Id = (int)command.ExecuteScalar()!;
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("DELETE FROM dbo.Items WHERE Id = @Id;", connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Item> GetAll()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SELECT Id, [Name], [Description], [Value] FROM dbo.Items ORDER BY Id;", connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            var items = new List<Item>();
            while (reader.Read())
            {
                items.Add(MapItem(reader));
            }
            return items;
        }

        public List<Item> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return GetAll();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SELECT Id, [Name], [Description], [Value] FROM dbo.Items WHERE [Name] LIKE @Name ORDER BY Id;", connection);
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 202).Value = $"%{name}%";
            connection.Open();
            using var reader = command.ExecuteReader();
            var items = new List<Item>();
            while (reader.Read())
            {
                items.Add(MapItem(reader));
            }
            return items;
        }

        public Item? GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SELECT Id, [Name], [Description], [Value] FROM dbo.Items WHERE Id = @Id;", connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapItem(reader) : null;
        }

        public void Update(Item item)
        {
            ArgumentNullException.ThrowIfNull(item);
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "UPDATE dbo.Items SET [Name] = @Name, [Description] = @Description, [Value] = @Value WHERE Id = @Id;",
                connection);
            AddParameters(command, item);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = item.Id;
            connection.Open();
            command.ExecuteNonQuery();
        }

        private static void AddParameters(SqlCommand command, Item item)
        {
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = item.Name;
            command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = item.Description ?? string.Empty;
            var valueParam = command.Parameters.Add("@Value", SqlDbType.Decimal);
            valueParam.Precision = 18;
            valueParam.Scale = 2;
            valueParam.Value = item.Value;
        }

        private static Item MapItem(SqlDataReader reader) => new Item
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
            Value = reader.GetDecimal(3)
        };
    }
}

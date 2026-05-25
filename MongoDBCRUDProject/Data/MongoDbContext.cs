namespace MongoDBCRUDProject.Data
{
    using MongoDB.Driver;
    using MongoDBCRUDProject.Models;

    public interface IMongoDbContext
    {
        IMongoCollection<Product> Products { get; }
    }

    public class MongoDbContext : IMongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(string connectionString, string databaseName)
        {
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<Product> Products => _database.GetCollection<Product>("products");
    }
}

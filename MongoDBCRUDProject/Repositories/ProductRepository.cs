namespace MongoDBCRUDProject.Repositories
{
    using MongoDB.Bson;
    using MongoDB.Driver;
    using MongoDBCRUDProject.Data;
    using MongoDBCRUDProject.Models;

    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(string id);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(string id, Product product);
        Task<bool> DeleteAsync(string id);
        Task<IEnumerable<Product>> GetByCategoryAsync(string category);
    }

    public class ProductRepository : IProductRepository
    {
        private readonly IMongoDbContext _context;

        public ProductRepository(IMongoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Find(FilterDefinition<Product>.Empty)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return null;

            return await _context.Products
                .Find(p => p.Id == objectId)
                .FirstOrDefaultAsync();
        }

        public async Task<Product> CreateAsync(Product product)
        {
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;
            await _context.Products.InsertOneAsync(product);
            return product;
        }

        public async Task<bool> UpdateAsync(string id, Product product)
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return false;

            product.UpdatedAt = DateTime.UtcNow;
            var result = await _context.Products.ReplaceOneAsync(
                p => p.Id == objectId,
                product
            );

            return result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return false;

            var result = await _context.Products
                .DeleteOneAsync(p => p.Id == objectId);

            return result.DeletedCount > 0;
        }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(string category)
        {
            return await _context.Products
                .Find(p => p.Category == category)
                .ToListAsync();
        }
    }
}

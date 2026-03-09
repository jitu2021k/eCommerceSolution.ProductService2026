using eCommerce.ProductService.DataAccessLayer.Context;
using eCommerce.ProductService.DataAccessLayer.Entities;
using eCommerce.ProductService.DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace eCommerce.ProductService.DataAccessLayer.Repositories
{
    public class ProductsRepository : IProductRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public ProductsRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Product?> AddProduct(Product product)
        {
            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProduct(Guid productID)
        {
            Product? existingProduct = await _dbContext.Products.FirstOrDefaultAsync(temp=>temp.ProductID == productID);

            if (existingProduct != null)
            {
                _dbContext.Products.Remove(existingProduct);
                int affectedRowCount = _dbContext.SaveChanges();
                return affectedRowCount > 0;
            }
            else
            {
                return false;
            }
        }

        public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
        {
            return await _dbContext.Products.FirstOrDefaultAsync(conditionExpression);
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _dbContext.Products.ToListAsync();
        }

        public async Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
        {
            var product = await _dbContext.Products.Where(conditionExpression).ToListAsync(); // ToListAsync();
            return product;
        }

        public async Task<Product?> UpdateProduct(Product product)
        {
            Product? existingProduct = await _dbContext.Products.FirstOrDefaultAsync(temp => temp.ProductID == product.ProductID);

            if(existingProduct == null)
            {
                return null;
            }
            else
            {
                existingProduct.ProductName = product.ProductName;
                existingProduct.Category = product.Category;
                existingProduct.UnitPrice = product.UnitPrice;
                existingProduct.QuantityInStock = product.QuantityInStock;

                await _dbContext.SaveChangesAsync();

                return existingProduct;
            }

        }
    }
}

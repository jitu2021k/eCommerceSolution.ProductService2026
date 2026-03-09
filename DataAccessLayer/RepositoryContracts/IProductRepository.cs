using eCommerce.ProductService.DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace eCommerce.ProductService.DataAccessLayer.RepositoryContracts
{
    /// <summary>
    /// Represents a repository for managing products table
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Retrieves all products asychronously.
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Product>> GetProducts();

        /// <summary>
        /// Retrives all products based on the specific condition asynchronously.
        /// </summary>
        /// <param name="conditionExpression">Condition to filter products</param>
        /// <returns></returns>
        Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression);

        /// <summary>
        /// Retrieves a single product based on the specific condition asynchronously.
        /// </summary>
        /// <param name="conditionExpression"></param>
        /// <returns></returns>
        Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression);

        /// <summary>
        /// Adds a new Product to the database asynchronously and returns the added product with generated ProductID.
        /// </summary>
        /// <param name="product">The product to be added</param>
        /// <returns>Returns the added product object or null if unsuccessful</returns>
        Task<Product?> AddProduct(Product product);

        /// <summary>
        /// Updates an existing Product in the database asynchronously.
        /// </summary>
        /// <param name="product">Product to be updated</param>
        /// <returns>Returns the updated product, null if not found</returns>
        Task<Product?> UpdateProduct(Product product);

        /// <summary>
        /// Deletes a Product from the database asynchronously based on the provided productId.
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        Task<bool> DeleteProduct(Guid productID);


    }
}

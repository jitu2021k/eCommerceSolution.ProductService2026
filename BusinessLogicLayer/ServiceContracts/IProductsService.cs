using eCommerce.ProductService.BusinessLogicLayer.DTO;
using eCommerce.ProductService.DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace eCommerce.ProductService.BusinessLogicLayer.ServiceContracts
{
    public interface IProductsService
    {
        /// <summary>
        ///  Retrives the list of products from the product repository
        /// </summary>
        /// <returns></returns>
        Task<List<ProductResponse?>> GetProducts();

        /// <summary>
        /// Retrives list of products matching with given condition
        /// </summary>
        /// <param name="conditionExpression">Expression that represents condition to check </param>
        /// <returns>Returns matching type</returns>
        Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression);

        /// <summary>
        /// Retrives the single product that mathces with given condition
        /// </summary>
        /// <param name="conditionExpression"> Express that represents the condition to check</param>
        /// <returns>Returns Product or null</returns>
        Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression);

        /// <summary>
        /// Adds (inserts) product to the table using product repository
        /// </summary>
        /// <param name="productRequest"></param>
        /// <returns>Product after inserting or null if unsuccessful</returns>
        Task<ProductResponse?> AddProduct(ProductAddRequest productRequest);

        /// <summary>
        /// Update the existing product to the table using product repository
        /// </summary>
        /// <param name="productUpdateRequest"></param>
        /// <returns>Returns product object after successful updation; otherwise null</returns>
        Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest);

        /// <summary>
        /// Deletes the existing product by given productId
        /// </summary>
        /// <param name="ProductId">ProductId to search and delete</param>
        /// <returns>Returns true if deletion is successful;otherwise false</returns>
        Task<bool> DeleteProduct(Guid ProductId);
    }
}

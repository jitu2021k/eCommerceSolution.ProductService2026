using AutoMapper;
using eCommerce.ProductService.BusinessLogicLayer.DTO;
using eCommerce.ProductService.BusinessLogicLayer.ServiceContracts;
using eCommerce.ProductService.DataAccessLayer.Entities;
using eCommerce.ProductService.DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace eCommerce.ProductService.BusinessLogicLayer.Services
{
    public class ProductService : IProductsService
    {
        private readonly IValidator<ProductAddRequest> _productAddRequestValidator;
        private readonly IValidator<ProductUpdateRequest> _productUpdateRequestValidator;
        private readonly IMapper _mapper;
        private readonly IProductRepository _productRepository;

        public ProductService(IValidator<ProductAddRequest> productAddRequestValidator,
                              IValidator<ProductUpdateRequest> productUpdateRequestValidator,
                              IMapper mapper,
                              IProductRepository productRepository)
        {
            _productAddRequestValidator = productAddRequestValidator;
            _productUpdateRequestValidator = productUpdateRequestValidator;
            _mapper = mapper;
            _productRepository = productRepository;
        }
        public async Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest)
        {
            // Null Check
            if (productAddRequest == null)
            {
                throw new ArgumentNullException(nameof(productAddRequest));
            }

            //Fluent Validation
            ValidationResult validationResult = await _productAddRequestValidator.ValidateAsync(productAddRequest);
            
            if(!validationResult.IsValid)
            {
                string errors = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage));
                throw new ArgumentException(errors);
            }

            //Map data from ProductAddRequest to Product Entity
            Product productInput = _mapper.Map<Product>(productAddRequest);

            Product? addedProduct  = await _productRepository.AddProduct(productInput);

            if(addedProduct == null)
            {
                return null;
            }

            ProductResponse addedProductResponse = _mapper.Map<ProductResponse>(addedProduct);
          
            return addedProductResponse;
        }

        public async Task<bool> DeleteProduct(Guid ProductId)
        {
            Product? product = await _productRepository.GetProductByCondition(temp => temp.ProductID == ProductId);
            
            if(product == null)
            {
                return false;
            }

            bool isDeleted = await _productRepository.DeleteProduct(ProductId);
            return isDeleted;
        }

        public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
        {
            Product? product = await _productRepository.GetProductByCondition(conditionExpression);
            if(product == null)
            {
                return null;
            }
            ProductResponse productResponse = _mapper.Map<ProductResponse>(product);
            return productResponse; 
        }

        public async Task<List<ProductResponse?>> GetProducts()
        {

            IEnumerable<Product?> products = await _productRepository.GetProducts();
           
            IEnumerable<ProductResponse?> productResponses = _mapper.Map<IEnumerable<ProductResponse>>(products);
            return productResponses.ToList();
        }

        public async Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
        {
            IEnumerable<Product?> products = await _productRepository.GetProductsByCondition(conditionExpression);

            IEnumerable<ProductResponse?> productResponses = _mapper.Map<IEnumerable<ProductResponse>>(products);
            return productResponses.ToList();
        }

        public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest)
        {
            Product? product = await _productRepository.GetProductByCondition(temp => temp.ProductID == productUpdateRequest.ProductID);

            if (product == null)
            {
                throw new ArgumentException("Invalid Product Id");
            }


            //Validare ProductUpdateRequest using Fluent Validation
            ValidationResult validationResult = await _productUpdateRequestValidator.ValidateAsync(productUpdateRequest);

            if (!validationResult.IsValid)
            {
                string errors = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage));
                throw new ArgumentException(errors);
            }

            Product productRequest = _mapper.Map<Product>(productUpdateRequest);
            Product? updatedResponse = await _productRepository.UpdateProduct(productRequest);

            if (updatedResponse == null)
            {
                return null;
            }   

            ProductResponse updatedProductResponse = _mapper.Map<ProductResponse>(updatedResponse);
            return updatedProductResponse;
        }
    }
}

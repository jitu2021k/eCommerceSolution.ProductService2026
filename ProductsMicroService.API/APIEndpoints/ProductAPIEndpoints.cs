using eCommerce.ProductService.BusinessLogicLayer.DTO;
using eCommerce.ProductService.BusinessLogicLayer.ServiceContracts;
using FluentValidation;
using FluentValidation.Results;

namespace ProductsMicroService.API.APIEndpoints
{
    public static class ProductAPIEndpoints
    {
        public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
        {
            //GET /api/products

            app.MapGet("/api/products", async (IProductsService productsService) =>
            {
                List<ProductResponse?> products =  await productsService.GetProducts();
                return Results.Ok(products);
            });

            // GET api/products/search/product-id/0000-0000-00000-0000-0000

            app.MapGet("/api/products/search/product-id/{ProductID:guid}", async (IProductsService productsService, Guid ProductID) =>
            {
                ProductResponse? products = await productsService.GetProductByCondition(temp=>temp.ProductID == ProductID);
                return Results.Ok(products);
            });

            // GET api/products/search/xxxxxxxxxxxx

            app.MapGet("/api/products/search/{SearchString}", async (IProductsService productsService, string SearchString) =>
            {
                List<ProductResponse?> productsByProductName = await productsService
                .GetProductsByCondition(temp => temp.ProductName != null && temp.ProductName.Contains(SearchString,StringComparison.OrdinalIgnoreCase));

                List<ProductResponse?> productsByCategory = await productsService
                .GetProductsByCondition(temp => temp.Category != null && temp.Category.Contains(SearchString, StringComparison.OrdinalIgnoreCase));

                var products = productsByProductName.Union(productsByCategory);

                return Results.Ok(products);
            });

            //POST
            app.MapPost("/api/products", async (IProductsService productsService,
                        IValidator<ProductAddRequest> productAddRequestValidator, 
                        ProductAddRequest addProduct) =>
            {
                //Validate AddProduct Request

                ValidationResult validationResult = await productAddRequestValidator.ValidateAsync(addProduct);

                if(!validationResult.IsValid)
                {
                    Dictionary<string, string[]> errors =
                    validationResult.Errors
                    .GroupBy(temp => temp.PropertyName)
                    .ToDictionary(grp => grp.Key, grp => grp.Select(err => err.ErrorMessage)
                    .ToArray());
                    return Results.ValidationProblem(errors);
                }

                ProductResponse? productResponse = await productsService.AddProduct(addProduct);
                if(productResponse != null)
                    return Results.Created($"/api/products/search/product-id/{productResponse.ProductID}",productResponse);
                else
                    return Results.Problem("There was a problem while adding the product. Please try again later.");
            });

            // PUT /api/products
            app.MapPut("/api/products", async (IProductsService productsService,
                 IValidator<ProductUpdateRequest> productUpdateRequestValidator, 
                 ProductUpdateRequest updateProduct) =>
            {
                //Validate UpdateProduct Request

                ValidationResult validationResult = await productUpdateRequestValidator.ValidateAsync(updateProduct);

                if (!validationResult.IsValid)
                {
                    Dictionary<string, string[]> errors =
                    validationResult.Errors
                    .GroupBy(temp => temp.PropertyName)
                    .ToDictionary(grp => grp.Key, grp => grp.Select(err => err.ErrorMessage)
                    .ToArray());
                    return Results.ValidationProblem(errors);
                }

                ProductResponse? updatedProductResponse = await productsService.UpdateProduct(updateProduct);
                if (updatedProductResponse != null)
                    return Results.Ok(updatedProductResponse);
                else
                    return Results.Problem("There was a problem while editing the product. Please try again later.");
            });


            //DELETE /api/products/00000-000000-00000-00000
            app.MapDelete("/api/products/{ProductID:guid}", async (IProductsService productsService, Guid ProductID) =>
            {
                bool isDeleted = await productsService.DeleteProduct(ProductID);
                if (isDeleted)
                    return Results.Ok(true);
                else
                    return Results.Problem("Error in Deleting product");
            });

            return app;
        }
    }
}

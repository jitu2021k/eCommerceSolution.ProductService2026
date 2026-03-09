using eCommerce.ProductService.BusinessLogicLayer.DTO;
using FluentValidation;

namespace eCommerce.ProductService.BusinessLogicLayer.Validators
{
    public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
    {
        public ProductUpdateRequestValidator()
        {
            RuleFor(temp => temp.ProductID)
                .NotEmpty().WithMessage("Product ID is required.");
            RuleFor(temp => temp.ProductName)
                .NotEmpty().WithMessage("Product name is required.");
            RuleFor(temp => temp.Category)
                .IsInEnum().WithMessage("Invalid category. Valid categories are: Electronics etc");
            RuleFor(temp => temp.UnitPrice)
                .InclusiveBetween(0, double.MaxValue).WithMessage($"Unit price shuolud between 0 to {double.MaxValue}.");
            RuleFor(temp => temp.QuantityInStock)
                .InclusiveBetween(0, int.MaxValue).WithMessage($"Quantity in stock shuolud between 0 to {int.MaxValue}.");
        }
    }
}

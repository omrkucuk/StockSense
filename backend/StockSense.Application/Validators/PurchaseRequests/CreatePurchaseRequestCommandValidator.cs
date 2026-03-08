using FluentValidation;
using StockSense.Application.Features.PurchaseRequests.Commands;
using StockSense.Application.Features.PurchaseRequests.Commands.CreatePurchaseRequest;

namespace StockSense.Application.Validators.PurchaseRequests;

public class CreatePurchaseRequestCommandValidator : AbstractValidator<CreatePurchaseRequestCommand>
{
    public CreatePurchaseRequestCommandValidator()
    {
        RuleFor(x => x.SupplierId)
            .NotEmpty().WithMessage("Supplier is required.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one item is required.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product is required.");

            item.RuleFor(x => x.RequestedQuantity)
                .GreaterThan(0).WithMessage("Requested quantity must be greater than 0.");

            item.RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price cannot be negative.");
        });
    }
}
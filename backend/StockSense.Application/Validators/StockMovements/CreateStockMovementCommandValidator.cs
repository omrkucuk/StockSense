using FluentValidation;
using StockSense.Application.Features.StockMovements.Commands;
using StockSense.Application.Features.StockMovements.Commands.CreateStockMovement;
using StockSense.Domain.Enums;

namespace StockSense.Application.Validators.StockMovements;

public class CreateStockMovementCommandValidator : AbstractValidator<CreateStockMovementCommand>
{
    public CreateStockMovementCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Product is required.");

        RuleFor(x => x.WarehouseId)
            .NotEmpty().WithMessage("Warehouse is required.");

        RuleFor(x => x.MovementType)
            .IsInEnum().WithMessage("Invalid movement type.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Unit price cannot be negative.");

        RuleFor(x => x.ReferenceNo)
            .MaximumLength(100).WithMessage("Reference no cannot exceed 100 characters.")
            .When(x => x.ReferenceNo != null);
    }
}
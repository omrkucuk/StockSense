using FluentValidation;
using StockSense.Application.Features.Warehouses.Commands;
using StockSense.Application.Features.Warehouses.Commands.CreateWarehouse;

namespace StockSense.Application.Validators.Warehouses;

public class CreateWarehouseCommandValidator : AbstractValidator<CreateWarehouseCommand>
{
    public CreateWarehouseCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Warehouse name is required.")
            .MaximumLength(200).WithMessage("Warehouse name cannot exceed 200 characters.");

        RuleFor(x => x.Location)
            .MaximumLength(500).WithMessage("Location cannot exceed 500 characters.")
            .When(x => x.Location != null);
    }
}
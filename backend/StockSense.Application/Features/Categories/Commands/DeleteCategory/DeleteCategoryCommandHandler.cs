using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public DeleteCategoryCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _uow.Categories.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Category), request.Id);

            var hasProducts = await _uow.Products.AnyAsync(p => p.CategoryId == request.Id && !p.IsDeleted);
            if (hasProducts)
                throw new BusinessException("Cannot delete category with existing products.");

            var hasSubCategories = await _uow.Categories.AnyAsync(c =>
                c.ParentCategoryId == request.Id && !c.IsDeleted);
            if (hasSubCategories)
                throw new BusinessException("Cannot delete category with existing sub-categories.");

            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;

            _uow.Categories.Update(category);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}

using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public UpdateCategoryCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _uow.Categories.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Category), request.Id);

            var nameExists = await _uow.Categories.AnyAsync(c =>
                c.Name == request.Name && c.Id != request.Id && !c.IsDeleted);
            if (nameExists)
                throw new ConflictException($"Category '{request.Name}' already exists.");

            if (request.ParentCategoryId.HasValue)
            {
                if (request.ParentCategoryId == request.Id)
                    throw new BusinessException("Category cannot be its own parent.");

                var parentExists = await _uow.Categories.AnyAsync(c =>
                    c.Id == request.ParentCategoryId && !c.IsDeleted);
                if (!parentExists)
                    throw new NotFoundException(nameof(Category), request.ParentCategoryId);
            }

            category.Name = request.Name;
            category.Description = request.Description;
            category.ParentCategoryId = request.ParentCategoryId;
            category.UpdatedAt = DateTime.UtcNow;

            _uow.Categories.Update(category);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}

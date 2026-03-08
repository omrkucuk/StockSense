using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
    {
        private readonly IUnitOfWork _uow;

        public CreateCategoryCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var nameExists = await _uow.Categories.AnyAsync(c => c.Name == request.Name && c.IsDeleted);
            if (nameExists)
            {
                throw new Exception("Category name already exists.");
            }

            if (request.ParentCategoryId.HasValue)
            {
                var parentExists = await _uow.Categories.AnyAsync(c => c.Id == request.ParentCategoryId && !c.IsDeleted);
                if (!parentExists)
                    throw new NotFoundException(nameof(Category), request.ParentCategoryId);
            }

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                ParentCategoryId = request.ParentCategoryId,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Categories.AddAsync(category);
            await _uow.SaveChangesAsync();

            return category.Id;
        }
    }
}

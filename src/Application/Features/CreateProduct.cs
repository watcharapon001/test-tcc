using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features;

public record CreateProductCommand : IRequest<Product>
{
    public string Code { get; init; } = string.Empty;
}

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Product>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var entity = new Product
        {
            Code = request.Code,
        };

        _context.Products.Add(entity);

        await _context.SaveChangesAsync(cancellationToken);

        return entity;
    }
}

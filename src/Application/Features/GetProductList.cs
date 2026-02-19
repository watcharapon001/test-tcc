using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features;

public record GetProductListQuery : IRequest<IEnumerable<Product>>;

public class GetProductListQueryHandler : IRequestHandler<GetProductListQuery, IEnumerable<Product>>
{
    private readonly IApplicationDbContext _context;

    public GetProductListQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> Handle(GetProductListQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products.ToListAsync(cancellationToken);
    }
}

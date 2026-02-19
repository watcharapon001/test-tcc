using Application.Common.Interfaces;
using Application.Features;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.Controllers;

public class ProductsController : BaseController
{
    [HttpGet]
    public async Task<IEnumerable<Product>> Get()
    {
        return await Mediator.Send(new GetProductListQuery());
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create(CreateProductCommand command)
    {
        try
        {
            var product = await Mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }
        catch (Exception ex)
        {
             // Ideally use a custom exception filter or middleware
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await Mediator.Send(new DeleteProductCommand(id));
        return NoContent();
    }
}

using Microsoft.AspNetCore.Mvc;
using StoreApp.Data;
using Microsoft.EntityFrameworkCore;

namespace StoreApp.Controllers;

// Base route for every action you add below: api/products
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly StoreContext _context;

    public ProductsController(StoreContext context)
    {
        _context = context;
    }

    // TODO 1 — GET api/products
    // Return all products. Support an optional `categoryId` query string parameter;
    // when present, only return products in that category.
    // Each item in the response should be a flat shape: { id, name, price, categoryName }
    // (do NOT return the raw Category navigation object).
    [HttpGet]
    public async Task<IActionResult> GetProducts(int? categoryId)
    {
        var query = _context.Products.AsQueryable();
        if (categoryId.HasValue)
        {
            query = query.Where(
                q => categoryId.Value == q.CategoryId
            );
        }
        var result = await query
            .Select(
                r => new
                {
                   id = r.Id,
                   name = r.Name,
                   price = r.Price,
                   categoryName = r.Category!.Name
                }
            )
            .ToListAsync();
            return Ok(result);

    }


    // TODO 2 — GET api/products/{id}
    // Return a single product in the same flat shape as above.
    // Return 404 Not Found if no product with that id exists.
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetProduct(int Id)
    {
        var query = _context.Products.AsQueryable();
        query = query.Where(
                q => Id == q.Id
            );
        var result = await query
            .Select(
                r => new
                {
                    id = r.Id,
                    name = r.Name,
                    price = r.Price,
                    categoryName = r.Category!.Name
                }
            )
            .FirstOrDefaultAsync();
        if (result != null)
        {
            return Ok(result);
        }
        else
        {
            return NotFound();
        }
    }


    // TODO 3 — POST api/products
    // Request body: { name, price, categoryId }
    // Validate: name must be non-empty, price must be > 0, categoryId must reference
    // an existing category. Return 400 Bad Request with a message if invalid.
    // On success, save the product and return 201 Created with the new product
    // (including its generated Id).
}

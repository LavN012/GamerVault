using GamerVault.Data;
using GamerVault.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[Route("api/products")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly GamerVaultDbContext _context;

    public ProductsController(GamerVaultDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await _context.Product.ToListAsync();
    }
}

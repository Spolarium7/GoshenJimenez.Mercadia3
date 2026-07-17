

using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    
    public ProductsController()
    {
    }

    [HttpGet]
    public List<ProductDto> GetProducts()
    {
        // Logic to retrieve products from the database or any other source
        return new List<ProductDto>
        {
            new ProductDto { Id = 1, Name = "Product 1", Price = 10.99m },
            new ProductDto { Id = 2, Name = "Product 2", Price = 15.49m },
            new ProductDto { Id = 3, Name = "Product 3", Price = 7.99m }
        };
    }
}

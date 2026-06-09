using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseApp.Data;
using WarehouseApp.Models;

namespace WarehouseApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WarehouseController : ControllerBase
{
    private readonly AppDbContext _db;

    public WarehouseController(AppDbContext db)
    {
        _db = db;
    }

    // ========== ТОВАРЫ ==========

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
        return Ok(products);
    }

    [HttpGet("products/{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return NotFound(new { message = "Товар не найден" });
        return Ok(product);
    }

    [HttpGet("products/barcode/{barcode}")]
    public async Task<IActionResult> GetProductByBarcode(string barcode)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Barcode == barcode);
        if (product == null)
            return NotFound(new { success = false, message = "Товар не найден" });
        return Ok(product);
    }

    [HttpPost("products")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> CreateProduct([FromBody] Product product)
    {
        // Проверка уникальности
        if (await _db.Products.AnyAsync(p => p.SKU == product.SKU))
            return BadRequest(new { message = "Товар с таким SKU уже существует" });

        if (await _db.Products.AnyAsync(p => p.Barcode == product.Barcode))
            return BadRequest(new { message = "Товар с таким штрих-кодом уже существует" });

        product.CreatedAt = DateTime.Now;
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Товар добавлен", product });
    }

    [HttpPut("products/{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product updatedProduct)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return NotFound(new { message = "Товар не найден" });

        product.Name = updatedProduct.Name;
        product.Price = updatedProduct.Price;
        product.Category = updatedProduct.Category;
        product.MinStock = updatedProduct.MinStock;

        await _db.SaveChangesAsync();
        return Ok(new { success = true, message = "Товар обновлен", product });
    }

    [HttpDelete("products/{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return NotFound(new { message = "Товар не найден" });

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Товар удален" });
    }

    // ========== СКЛАДСКИЕ ОПЕРАЦИИ ==========

    [HttpPost("receipt")]
    public async Task<IActionResult> ReceiveGoods([FromBody] ReceiptRequest request)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Barcode == request.Barcode);
        if (product == null)
            return BadRequest(new { success = false, message = "Товар не найден" });

        // Увеличиваем количество
        product.Quantity += request.Quantity;

        // Записываем транзакцию
        var transaction = new Transaction
        {
            ProductId = product.Id,
            Type = "ПРИХОД",
            Quantity = request.Quantity,
            Price = request.Price > 0 ? request.Price : product.Price,
            Comment = request.Comment,
            Date = DateTime.Now,
            Operator = User.Identity?.Name ?? "Система"
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = $"Товар принят. Новый остаток: {product.Quantity}",
            product = product,
            currentStock = product.Quantity
        });
    }

    [HttpPost("shipping")]
    public async Task<IActionResult> ShipGoods([FromBody] ShippingRequest request)
    {
        var product = await _db.Products.FindAsync(request.ProductId);
        if (product == null)
            return BadRequest(new { success = false, message = "Товар не найден" });

        if (product.Quantity < request.Quantity)
        {
            return BadRequest(new
            {
                success = false,
                message = $"Недостаточно товара на складе. Доступно: {product.Quantity}, Запрошено: {request.Quantity}"
            });
        }

        // Уменьшаем количество
        product.Quantity -= request.Quantity;

        // Записываем транзакцию
        var transaction = new Transaction
        {
            ProductId = product.Id,
            Type = "ОТГРУЗКА",
            Quantity = request.Quantity,
            Price = product.Price,
            Comment = request.Comment,
            Date = DateTime.Now,
            Operator = User.Identity?.Name ?? "Система"
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        var warning = "";
        if (product.Quantity <= product.MinStock)
        {
            warning = $" ВНИМАНИЕ! Остаток ниже минимального ({product.Quantity} < {product.MinStock})";
        }

        return Ok(new
        {
            success = true,
            message = $"Товар отгружен. Остаток: {product.Quantity}" + warning,
            product = product,
            currentStock = product.Quantity,
            isLowStock = product.Quantity <= product.MinStock
        });
    }

    // ========== ОТЧЕТЫ И СТАТИСТИКА ==========

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions([FromQuery] int limit = 50)
    {
        var transactions = await _db.Transactions
            .Include(t => t.ProductId)
            .OrderByDescending(t => t.Date)
            .Take(limit)
            .ToListAsync();

        // Получаем названия товаров
        var result = new List<object>();
        foreach (var t in transactions)
        {
            var product = await _db.Products.FindAsync(t.ProductId);
            result.Add(new
            {
                t.Id,
                ProductName = product?.Name ?? "Товар удален",
                t.Type,
                t.Quantity,
                t.Price,
                Total = t.Quantity * t.Price,
                t.Comment,
                t.Date,
                t.Operator
            });
        }

        return Ok(result);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStockProducts()
    {
        var products = await _db.Products
            .Where(p => p.Quantity <= p.MinStock)
            .OrderBy(p => p.Quantity)
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStatistics()
    {
        var totalProducts = await _db.Products.CountAsync();
        var totalItems = await _db.Products.SumAsync(p => p.Quantity);
        var lowStockCount = await _db.Products.CountAsync(p => p.Quantity <= p.MinStock);
        var totalValue = await _db.Products.SumAsync(p => p.Quantity * p.Price);

        return Ok(new
        {
            totalProducts,
            totalItems,
            lowStockCount,
            totalValue,
            todayTransactions = await _db.Transactions.CountAsync(t => t.Date.Date == DateTime.Today)
        });
    }
}

public class ReceiptRequest
{
    public string Barcode { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string? Comment { get; set; }
}

public class ShippingRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Comment { get; set; }
}
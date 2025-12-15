
namespace StockAPI.Models;

public class Stock
{
    public int ID { get; set; }
    public int ProductID { get; set; }
    public string? ProductCode { get; set; }
    public int? StockQuantity { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
}

public class Product
{
    public int ID { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public string? Image { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
}

public class ProductOutput : Product
{
    public int? StockQuantity { get; set; }
}

public class ProductInput
{
    public int? ID { get; set; }
    public int? StockQuantity { get; set; }
}

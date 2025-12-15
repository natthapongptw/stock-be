using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using StockAPI.Models;

namespace StockAPI.Services;

public class StockService
{
    private readonly IConfiguration _config;

    public StockService(IConfiguration config)
    {
        _config = config;
    }

    public IEnumerable<ProductOutput> GetProductAll()
    {
        using var connection = new SqlConnection(
            _config.GetConnectionString("Default")
        );

        return connection.Query<ProductOutput>(
            "sp_Product_Get_All",
            commandType: CommandType.StoredProcedure
        );
    }

    public bool UpdateStock(List<ProductInput> updatedProducts)
    {
        using var connection = new SqlConnection(_config.GetConnectionString("Default"));
        
        foreach (var product in updatedProducts)
        {
            connection.Execute(
                "sp_Product_Update",
                new { product.ID, product.StockQuantity },
                commandType: CommandType.StoredProcedure
            );
        }

        return true;
    }
}

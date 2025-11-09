using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Sales.Contracts;

namespace Sales;

public static class SalesExtension
{
    public static void AddSales(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/sales", async cont =>
        {
            await cont.Response.WriteAsJsonAsync(new Sale() { Name = "Sale name #1" });
            return;
        });

    }
}

using DotNetCore.CAP;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Orders.Contracts;

namespace Orders;

public static class OrdersExtension
{
    public static void AddOrders(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/orders", async (cont) =>
        {
            var publisher = cont.RequestServices.GetService<ICapPublisher>();
            var order = new Order() { Price = 10.0m };
            publisher.Publish(nameof(Order), order);

            await cont.Response.WriteAsJsonAsync(order);
            return;
        });
    }
}

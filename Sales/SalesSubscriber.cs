using DotNetCore.CAP;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Orders.Contracts;

namespace Sales;

public class SalesSubscriber : ICapSubscribe
{
    private readonly ILogger<SalesSubscriber> logger;

    public SalesSubscriber(ILogger<SalesSubscriber> logger)
    {
        this.logger = logger;
    }

    [CapSubscribe(nameof(Order))]
    public void HandleOrderPlaced(Order param)
    {
        logger.LogInformation($"Sales subscriber: Order Placed {param}");
    }
}

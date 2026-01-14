using System;
using DealHome.BLL.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace TimeStockFunction;

public class TimeStock
{
    private readonly ILogger _logger;
    private readonly INotificationService _notificationService;

    public TimeStock(ILoggerFactory loggerFactory, INotificationService notificationService)
    {
        _logger = loggerFactory.CreateLogger<TimeStock>();
        _notificationService = notificationService;
    }

    [Function("TimeStock")]
    public void Run([TimerTrigger("0 */1 * * * *")] TimerInfo myTimer)
    {
        var messagge = $"Hello dear, {DateTime.Now}";

        _notificationService.SendNotification(messagge);
    }
}
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VerstaDeliveryService.Application.Abstractions;
using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;
using VerstaDeliveryService.Infrastructure.DataAccess;
using VerstaDeliveryService.Infrastructure.DataAccess.Converters;
using VerstaDeliveryService.Infrastructure.DataAccess.Handlers;
using VerstaDeliveryService.Infrastructure.DataAccess.Repositories;
using Xunit;
using Xunit.Sdk;

namespace VerstaDelivery.IntegrationTests;

public sealed class OrderRepositoryTests
{
    private static string GetPostgresConnectionString()
    {
        return Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING") ?? "Host=localhost;Database=orders_test;Username=postgres;Password=postgres";
    }

    private static async Task<NpgsqlConnection?> CreateOpenConnectionAsync()
    {
        var connection = new NpgsqlConnection(GetPostgresConnectionString());

        try
        {
            await connection.OpenAsync();
            return connection;
        }
        catch
        {
            return null;
        }
    }

    [Fact]
    public async Task AddAndGetById_ReturnsSavedOrder()
    {
        await using var connection = await CreateOpenConnectionAsync();
        if (connection is null)
        {
            return;
        }

        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseNpgsql(connection)
            .Options;

        await using (var context = new OrderDbContext(options))
        {
            await context.Database.EnsureCreatedAsync();
            var converter = new OrderConverter();
            var orderHandler = new OrderHandler(context);
            var repository = new OrderRepository(orderHandler,  converter);

            var order = new OrderDto()
            {
                OrderId = Guid.NewGuid(),
                SenderCity = "Moscow",
                SenderAddress = "Lenina 1",
                RecipientCity = "Saint Petersburg",
                RecipientAddress = "Nevsky 10",
                Weight = 7.5m,
                PickupDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                CreatedAt = DateTime.UtcNow
            };

            var saved = await repository.AddAsync(order, CancellationToken.None);
            var loaded = await repository.GetByIdAsync(saved.OrderId, CancellationToken.None);

            Assert.NotNull(loaded);
            Assert.Equal(saved.OrderId, loaded!.OrderId);
            Assert.Equal("Moscow", loaded.SenderCity);
            Assert.Equal("Saint Petersburg", loaded.RecipientCity);
        }
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOrdersInDescendingOrder()
    {
        await using var connection = await CreateOpenConnectionAsync();
        if (connection is null)
        {
            return;
        }

        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseNpgsql(connection)
            .Options;

        await using (var context = new OrderDbContext(options))
        {
            await context.Database.EnsureCreatedAsync();
            var converter = new OrderConverter();
            var orderHandler = new OrderHandler(context);
            var repository = new OrderRepository(orderHandler,  converter);

            var firstOrder = new OrderDto()
            {
                OrderId = Guid.NewGuid(),
                SenderCity = "CityA",
                SenderAddress = "AddressA",
                RecipientCity = "CityB",
                RecipientAddress = "AddressB",
                Weight = 1.0m,
                PickupDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)),
                CreatedAt = DateTime.UtcNow.AddMinutes(-10)
            };

            var secondOrder = new OrderDto()
            {
                OrderId = Guid.NewGuid(),
                SenderCity = "CityC",
                SenderAddress = "AddressC",
                RecipientCity = "CityD",
                RecipientAddress = "AddressD",
                Weight = 2.0m,
                PickupDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
                CreatedAt = DateTime.UtcNow
            };

            await repository.AddAsync(firstOrder, CancellationToken.None);
            await repository.AddAsync(secondOrder, CancellationToken.None);

            var orders = await repository.GetAllAsync(CancellationToken.None);

            Assert.Equal(2, orders.Count);
            Assert.Equal(secondOrder.OrderId, orders[0].OrderId);
            Assert.Equal(firstOrder.OrderId, orders[1].OrderId);
        }
    }
}

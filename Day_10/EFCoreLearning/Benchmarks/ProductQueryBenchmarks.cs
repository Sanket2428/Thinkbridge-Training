
using BenchmarkDotNet.Attributes;
using EFCoreLearning.Data;
using EFCoreLearning.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreLearning.Benchmarks;

[MemoryDiagnoser]
public class ProductQueryBenchmarks
{
    private DbContextOptions<AppDbContext> _options = null!;

    [GlobalSetup]
    public void Setup()
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "EFCORELEARNING_CONNECTION")
            ?? throw new InvalidOperationException(
                "Set the EFCORELEARNING_CONNECTION environment variable.");

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(
                connectionString,
                sqlOptions => sqlOptions.CommandTimeout(120))
            .Options;
    }

    [Benchmark(Baseline = true)]
    public async Task<int> Tracking()
    {
        await using var context = new AppDbContext(_options);

        var products = await context.Products.ToListAsync();

        return products.Count;
    }

    [Benchmark]
    public async Task<int> NoTracking()
    {
        await using var context = new AppDbContext(_options);

        var products = await context.Products
            .AsNoTracking()
            .ToListAsync();

        return products.Count;
    }

    [Benchmark]
    public async Task<int> NoTrackingWithIdentityResolution()
    {
        await using var context = new AppDbContext(_options);

        var products = await context.Products
            .AsNoTrackingWithIdentityResolution()
            .ToListAsync();

        return products.Count;
    }
}

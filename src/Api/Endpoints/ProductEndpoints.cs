using System.Security.Cryptography;
using Api.Contracts;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProducts(this WebApplication app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        // GET /api/products
        group.MapGet("/", (ICatalogStore store) =>
                TypedResults.Ok(store.List().Select(p => p.ToDto()).ToList()))
            .WithName("ListProducts")
            .WithSummary("Список товарів");

        // GET /api/products/low-stock?threshold=5
        group.MapGet("/low-stock",
                Results<Ok<List<ProductDto>>, ValidationProblem>
                (int? threshold, ICatalogStore store) =>
                {
                    int limit = threshold ?? 5;

                    if (limit < 0)
                        return TypedResults.ValidationProblem(
                            new Dictionary<string, string[]>
                            {
                                ["threshold"] = ["Поріг не може бути від'ємним."]
                            });

                    var result = store.List()
                        .Where(p => p.Quantity <= limit)
                        .OrderBy(p => p.Quantity)
                        .Select(p => p.ToDto())
                        .ToList();

                    return TypedResults.Ok(result);
                })
            .WithName("LowStockProducts")
            .WithSummary("Товари із залишком не більше threshold (за замовчуванням 5)");

        // GET /api/products/{id}
        group.MapGet("/{id}",
                Results<Ok<ProductDto>, NotFound> (string id, ICatalogStore store) =>
                {
                    if (store.GetById(id) is { } found)
                        return TypedResults.Ok(found.ToDto());

                    return TypedResults.NotFound();
                })
            .WithName("GetProduct")
            .WithSummary("Товар за id");

        // POST /api/products
        group.MapPost("/",
                Results<Created<ProductDto>, ValidationProblem>
                (SaveProductRequest request, ICatalogStore store) =>
                {
                    if (!request.TryValidate(out var errors))
                        return TypedResults.ValidationProblem(errors);

                    var id = Convert.ToHexString(RandomNumberGenerator.GetBytes(4))
                        .ToLowerInvariant();

                    var created = Product.Create(
                        id, request.Sku, request.Name, request.Unit, request.Quantity);

                    store.Add(created);

                    return TypedResults.Created(
                        $"/api/products/{created.Id}", created.ToDto());
                })
            .WithName("CreateProduct")
            .WithSummary("Створити товар");

        // PUT /api/products/{id}
        group.MapPut("/{id}",
                Results<Ok<ProductDto>, NotFound, ValidationProblem>
                (string id, SaveProductRequest request, ICatalogStore store) =>
                {
                    if (!request.TryValidate(out var errors))
                        return TypedResults.ValidationProblem(errors);

                    if (store.GetById(id) is null)
                        return TypedResults.NotFound();

                    // PUT повністю замінює стан: створюємо новий Product з тим самим id.
                    var replacement = Product.Create(
                        id, request.Sku, request.Name, request.Unit, request.Quantity);

                    store.Update(replacement);

                    return TypedResults.Ok(replacement.ToDto());
                })
            .WithName("UpdateProduct")
            .WithSummary("Повністю замінити товар");

        // DELETE /api/products/{id}
        group.MapDelete("/{id}",
                Results<NoContent, NotFound> (string id, ICatalogStore store) =>
                {
                    if (store.Remove(id))
                        return TypedResults.NoContent();

                    return TypedResults.NotFound();
                })
            .WithName("DeleteProduct")
            .WithSummary("Видалити товар");
    }
}
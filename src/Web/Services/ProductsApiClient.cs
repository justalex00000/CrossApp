using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Web.Contracts;

namespace Web.Services;

public sealed class ProductsApiClient(HttpClient http)
{
    public async Task<List<ProductModel>> ListAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<ProductModel>>("api/products", ct) ?? [];

    public async Task<ProductModel?> FindAsync(string id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync(
            $"api/products/{Uri.EscapeDataString(id)}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductModel>(ct);
    }

    public Task<ApiResult> CreateAsync(ProductModel m, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, "api/products", m, ct);

    public Task<ApiResult> UpdateAsync(ProductModel m, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"api/products/{Uri.EscapeDataString(m.Id)}", m, ct);

    public static string Describe(HttpRequestException ex) =>
        ex.StatusCode is { } code
            ? $"Сервер повернув {(int)code}."
            : "Api недоступний. Перевірте, чи запущено src/Api.";

    private async Task<ApiResult> SendAsync(
        HttpMethod method, string url, ProductModel model, CancellationToken ct)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url)
            {
                Content = JsonContent.Create(model)
            };

            using var response = await http.SendAsync(request, ct);

            if (response.IsSuccessStatusCode)
                return new ApiResult(true);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return new ApiResult(false, "Запис не знайдено — можливо, його вже видалили.");

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var problem = await ReadProblemAsync(response, ct);

                return problem?.Errors is { Count: > 0 }
                    ? new ApiResult(false, "Дані не пройшли перевірку.", problem.Errors)
                    : new ApiResult(false, problem?.Title ?? "Некоректний запит.");
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var problem = await ReadProblemAsync(response, ct);
                return new ApiResult(false, problem?.Detail ?? "Конфлікт даних.");
            }

            return new ApiResult(false, $"Сервер повернув {(int)response.StatusCode}.");
        }
        catch (HttpRequestException) 
        {
            return new ApiResult(false, "Api недоступний. Перевірте, чи запущено src/Api.");
        }
    }

    private static async Task<ValidationProblemResponse?> ReadProblemAsync(
        HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<ValidationProblemResponse>(ct);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return null; 
        }
    }
}
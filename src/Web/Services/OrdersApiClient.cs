using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using OrderApp.Contracts;
using Web.Contracts;

namespace Web.Services;

public sealed class OrdersApiClient(HttpClient http)
{
  public async Task<List<OrderDto>> ListAsync(
      string? search = null,
      string sort = "dateAsc",
      CancellationToken ct = default)
  {
    var orders = new List<OrderDto>();
    int page = 1;

    while (true)
    {
      ct.ThrowIfCancellationRequested();

      string url =
          $"api/orders?page={page}&pageSize=100" +
          $"&sort={Uri.EscapeDataString(sort)}";

      if (!string.IsNullOrWhiteSpace(search))
      {
        url += $"&search={Uri.EscapeDataString(search)}";
      }

      var result =
          await http.GetFromJsonAsync<PagedResult<OrderDto>>(
              url, ct);

      if (result is null || result.Items.Count == 0)
        break;

      orders.AddRange(result.Items);

      if (orders.Count >= result.Total)
        break;

      page++;
    }

    return orders;
  }

  public async Task<OrderDto?> FindAsync(
      string id,
      CancellationToken ct = default)
  {
    using var response = await http.GetAsync(
        $"api/orders/{Uri.EscapeDataString(id)}", ct);

    if (response.StatusCode == HttpStatusCode.NotFound)
      return null;

    response.EnsureSuccessStatusCode();

    return await response.Content
        .ReadFromJsonAsync<OrderDto>(ct);
  }

  public Task<ApiResult> CreateAsync(
      SaveOrderModel model,
      CancellationToken ct = default)
  {
    return SendAsync(
        HttpMethod.Post,
        "api/orders",
        ToRequest(model),
        ct);
  }

  public Task<ApiResult> UpdateAsync(
      string id,
      SaveOrderModel model,
      CancellationToken ct = default)
  {
    return SendAsync(
        HttpMethod.Put,
        $"api/orders/{Uri.EscapeDataString(id)}",
        ToRequest(model),
        ct);
  }

  public Task<ApiResult> DeleteAsync(
      string id,
      CancellationToken ct = default)
  {
    return SendAsync(
        HttpMethod.Delete,
        $"api/orders/{Uri.EscapeDataString(id)}",
        null,
        ct);
  }

  private static SaveOrderRequest ToRequest(
      SaveOrderModel model)
  {
    return new SaveOrderRequest(
        model.CustomerId,
        model.Lines.Select(line =>
            new SaveOrderLineRequest(
                line.ProductId,
                line.Name,
                line.Price,
                line.Quantity
            )).ToList()
    );
  }

  private async Task<ApiResult> SendAsync(
      HttpMethod method,
      string url,
      SaveOrderRequest? model,
      CancellationToken ct)
  {
    try
    {
      using var request =
          new HttpRequestMessage(method, url);

      if (model is not null)
        request.Content = JsonContent.Create(model);

      using var response = await http.SendAsync(request, ct);

      if (response.IsSuccessStatusCode)
        return new ApiResult(true);

      if (response.StatusCode == HttpStatusCode.NotFound)
      {
        return new ApiResult(
            false, "Замовлення не знайдено.");
      }

      if (response.StatusCode == HttpStatusCode.BadRequest ||
          response.StatusCode == HttpStatusCode.Conflict)
      {
        var problem = await ReadProblemAsync(response, ct);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
          return new ApiResult(
              false,
              problem?.Title ?? "Дані не пройшли перевірку.",
              problem?.Errors);
        }

        return new ApiResult(
            false,
            problem?.Detail ??
            problem?.Title ??
            "Порушено бізнес-правило замовлення.");
      }

      return new ApiResult(
          false,
          $"Сервер повернув помилку {(int)response.StatusCode}.");
    }
    catch (HttpRequestException)
    {
      return new ApiResult(
          false,
          "API недоступний. Перевірте, чи запущено src/Api.");
    }
    catch (OperationCanceledException)
        when (!ct.IsCancellationRequested)
    {
      return new ApiResult(
          false,
          "Перевищено час очікування відповіді API.");
    }
  }

  private static async Task<ProblemResponse?> ReadProblemAsync(
      HttpResponseMessage response,
      CancellationToken ct)
  {
    try
    {
      return await response.Content
          .ReadFromJsonAsync<ProblemResponse>(ct);
    }
    catch (JsonException)
    {
      return null;
    }
    catch (NotSupportedException)
    {
      return null;
    }
  }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PortfolioPulseHub.Models;
using System.Net.Http.Json;

namespace PortfolioPulseHub.Components;

public class LatestGENewsViewComponent : ViewComponent
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public LatestGENewsViewComponent(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Finnhub:ApiKey"] 
                  ?? throw new ArgumentNullException("Add Finnhub:ApiKey to appsettings.json");
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var fromDate = DateTime.UtcNow.AddMonths(-1).ToString("yyyy-MM-dd");
        var toDate   = DateTime.UtcNow.ToString("yyyy-MM-dd");

        var url = $"https://finnhub.io/api/v1/company-news?symbol=GE&from={fromDate}&to={toDate}&token={_apiKey}";

        var newsList = await _httpClient.GetFromJsonAsync<List<GENewsItem>>(url)
                       ?? new List<GENewsItem>();

        return View(newsList);   // Looks for the Default.cshtml we create next
    }
}
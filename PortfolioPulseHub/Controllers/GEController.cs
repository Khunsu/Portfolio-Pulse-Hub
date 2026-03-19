using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using PortfolioPulseHub.Models;

namespace PortfolioPulseHub.Controllers;

public class GEController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    // Constructor pulls free API key from config
    public GEController(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Finnhub:ApiKey"] 
                  ?? throw new ArgumentNullException("Add Finnhub:ApiKey to appsettings.json");
    }

    public async Task<IActionResult> Index()
    {
        // Free stock news API (Finnhub — specifically made for tickers like GE)
        var fromDate = DateTime.UtcNow.AddMonths(-1).ToString("yyyy-MM-dd");
        var toDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
        
        var url = $"https://finnhub.io/api/v1/company-news?symbol=GE&from={fromDate}&to={toDate}&token={_apiKey}";

        // Fetches JSON and automatically deserializes it
        var newsList = await _httpClient.GetFromJsonAsync<List<GENewsItem>>(url) 
                       ?? new List<GENewsItem>();

        return View(newsList);
    }
}


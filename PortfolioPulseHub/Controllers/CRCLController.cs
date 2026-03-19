using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PortfolioPulseHub.Models;
using System.Net.Http.Json;

namespace PortfolioPulseHub.Controllers;

public class CRCLController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public CRCLController(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Finnhub:ApiKey"] ?? throw new ArgumentNullException("Finnhub:ApiKey");
    }

    public async Task<IActionResult> Index()
    {
        var fromDate = DateTime.UtcNow.AddMonths(-1).ToString("yyyy-MM-dd");
        var toDate   = DateTime.UtcNow.ToString("yyyy-MM-dd");

        var url = $"https://finnhub.io/api/v1/company-news?symbol=CRCL&from={fromDate}&to={toDate}&token={_apiKey}";

        var newsList = await _httpClient.GetFromJsonAsync<List<GENewsItem>>(url) ?? new List<GENewsItem>();

        return View(newsList);
    }
}
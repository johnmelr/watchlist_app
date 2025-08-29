using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WatchListApp.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WatchListApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    // private readonly HttpClient httpClient;

    private readonly string baseUrl;

    public HomeController(ILogger<HomeController> logger, IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;

        var httpClient = _httpClientFactory.CreateClient();

        baseUrl = configuration["WebApiUrl"]!;

        if (string.IsNullOrEmpty(baseUrl)) throw new Exception("Web API URL is empty. Check app settings configuration.");
    }

    public async Task<IActionResult> Index()
    {
        var httpClient = _httpClientFactory.CreateClient();
        httpClient.BaseAddress = new Uri(baseUrl);

        var users = await GetUsers();

        var watchList = new List<WatchListUserDTO>();

        foreach (var user in users!)
        {
            var userWatchList = await httpClient.GetFromJsonAsync<WatchListUserDTO>(
                $"watchlist/{user.UserId}");

            Console.WriteLine(JsonSerializer.Serialize(userWatchList));
            watchList.Add(userWatchList!);
        }

        return View(watchList);
    }

    [NonAction]
    public async Task<List<WatchListUserDTO>?> GetUsers()
    {
        var httpClient = _httpClientFactory.CreateClient();
        httpClient.BaseAddress = new Uri(baseUrl);

        var users = await httpClient.GetFromJsonAsync<List<WatchListUserDTO>>("watchlist/users");

        return users;
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

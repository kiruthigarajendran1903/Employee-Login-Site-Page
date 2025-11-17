using EmployeeRazorPage.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace EmployeeRazorPage.Pages
{
    public class HomeModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public HomeModel(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        public List<Employee> Employees { get; set; } = new();
        public string Token { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
           var token = HttpContext.Session.GetString("JWToken") ?? "";
            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Login");

            Token = token;

            var client = _httpClientFactory.CreateClient();
            var baseUrl = _config["ApiSettings:BaseUrl"];
/*            client.BaseAddress = new Uri("https://localhost:7133/"); 
*/            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);

            var response = await client.GetAsync($"{baseUrl}employees");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Employees = JsonSerializer.Deserialize<List<Employee>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }

            return Page();
        }
    }
}
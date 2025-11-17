using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text;

namespace EmployeeRazorPage.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public LoginModel(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        [BindProperty] 
        public string Username { get; set; } = string.Empty;
        [BindProperty] 
        public string Password { get; set; } = string.Empty;

    

        public async Task<IActionResult> OnPostAsync()
        {

            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                TempData["ErrorMessage"] = "Please enter both username and password.";
                return Page();
            }
            var apiUrl = _config["ApiSettings:BaseUrl"];

            var client = _httpClientFactory.CreateClient();


            var loginData = new { Username, Password };
            var json = JsonSerializer.Serialize(loginData);


/*            client.BaseAddress = new Uri("https://localhost:7133/api/"); 
*/
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{apiUrl}Auth/login", content);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(result);
                var token = doc.RootElement.GetProperty("token").GetString();

                if (!string.IsNullOrEmpty(token))
                {
                    HttpContext.Session.SetString("JWToken", token);
                    return RedirectToPage("/Home");
                }
            }


                TempData["ErrorMessage"] = "Wrong credentials";
                return Page();
            }
        }
    }



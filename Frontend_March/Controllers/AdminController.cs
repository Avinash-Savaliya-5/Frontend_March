using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace Clinic_Queue_Management_FrontendExam.Controllers
{
    public class AdminController : Controller
    {
        private readonly string _base = "https://cmsback.sampaarsh.cloud";

        private HttpClient GetClient()
        {
            var token = HttpContext.Session.GetString("token");
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public async Task<IActionResult> Users()
        {
            var client = GetClient();
            var res  = await client.GetAsync(_base + "/admin/users");
            var data = await res.Content.ReadAsStringAsync();

            if (!res.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load users.";
                return View(null);
            }

            var users = JsonConvert.DeserializeObject<dynamic>(data);
            return View(users);
        }
        
        [HttpPost]
        public async Task<IActionResult> CreateUser(string name, string email, string password, string role)
        {
            var client = GetClient();

            var payload = new { name, email, password, role };
            var json    = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var res  = await client.PostAsync(_base + "/admin/users", content);
            var data = await res.Content.ReadAsStringAsync();

            if (!res.IsSuccessStatusCode)
            {
                JObject err = JObject.Parse(data);
                TempData["Error"] = (string?)err["error"] ?? "Failed to create user.";
            }
            else
            {
                TempData["Success"] = $"{role.ToUpper()[0] + role.Substring(1)} '{name}' created successfully.";
            }

            return RedirectToAction("Users");
        }
    }
}
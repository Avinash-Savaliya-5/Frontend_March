using System.Text;
using Clinic_Queue_Management_FrontendExam.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Clinic_Queue_Management_FrontendExam.Controllers
{
    public class AuthController : Controller
    {
        private readonly string _base = "https://cmsback.sampaarsh.cloud";

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            using HttpClient client = new HttpClient();

            var payload = new { email = model.Email, password = model.Password };
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(_base + "/auth/login", content);
            var raw = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                JObject err = JObject.Parse(raw);
                ViewBag.Error = (string?)err["error"] ?? "Login failed. Please try again.";
                return View(model);
            }

            var result = JsonConvert.DeserializeObject<LoginResponse>(raw);

            if (result?.token == null)
            {
                ViewBag.Error = "Unexpected response from server. Please try again.";
                return View(model);
            }

            HttpContext.Session.SetString("token", result.token);
            HttpContext.Session.SetString("role", result.user.role);
            HttpContext.Session.SetString("userName", result.user.name ?? "");
            HttpContext.Session.SetString("clinicName", result.user.clinicName ?? "");

            return result.user.role switch
            {
                "admin"        => RedirectToAction("Users",     "Admin"),
                "patient"      => RedirectToAction("Dashboard", "Patient"),
                "receptionist" => RedirectToAction("Queue",     "Receptionist"),
                "doctor"       => RedirectToAction("Queue",     "Doctor"),
                _              => View(model)
            };
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
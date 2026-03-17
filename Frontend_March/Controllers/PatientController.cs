using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace Clinic_Queue_Management_FrontendExam.Controllers
{
    public class PatientController : Controller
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

        public IActionResult Dashboard() => View();

        public IActionResult Book() => View();

        [HttpPost]
        public async Task<IActionResult> Book(string appointmentDate, string timeSlot)
        {
            var client  = GetClient();
            var payload = new { appointmentDate, timeSlot };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            var res  = await client.PostAsync(_base + "/appointments", content);
            var data = await res.Content.ReadAsStringAsync();

            if (!res.IsSuccessStatusCode)
            {
                JToken parsed = JToken.Parse(data);
                TempData["BookError"] = parsed["error"]?.ToString() ?? "Booking failed. Please try again.";
                return RedirectToAction("Book");
            }

            TempData["BookSuccess"] = "Appointment booked successfully!";
            return RedirectToAction("Appointments");
        }

        public async Task<IActionResult> Appointments()
        {
            var client = GetClient();
            var res    = await client.GetAsync(_base + "/appointments/my");
            var data   = await res.Content.ReadAsStringAsync();

            JToken parsed = JToken.Parse(data);

            JArray list;
            if (parsed is JArray arr)
                list = arr;
            else if (parsed is JObject obj && obj["appointments"] is JArray nested)
                list = nested;
            else
                list = new JArray();

            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = GetClient();
            var res    = await client.GetAsync(_base + "/appointments/" + id);
            var data   = await res.Content.ReadAsStringAsync();
            var item   = JToken.Parse(data);
            return View(item);
        }

        public async Task<IActionResult> Prescriptions()
        {
            var client = GetClient();
            var res    = await client.GetAsync(_base + "/prescriptions/my");
            var data   = await res.Content.ReadAsStringAsync();

            JToken parsed = JToken.Parse(data);
            JArray list = parsed is JArray a ? a
                        : parsed is JObject o && o["prescriptions"] is JArray n ? n
                        : new JArray();

            return View(list);
        }

        public async Task<IActionResult> Reports()
        {
            var client = GetClient();
            var res    = await client.GetAsync(_base + "/reports/my");
            var data   = await res.Content.ReadAsStringAsync();

            JToken parsed = JToken.Parse(data);
            JArray list = parsed is JArray a ? a
                        : parsed is JObject o && o["reports"] is JArray n ? n
                        : new JArray();

            return View(list);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;

namespace Clinic_Queue_Management_FrontendExam.Controllers
{
    public class DoctorController : Controller
    {
        private string baseUrl = "https://cmsback.sampaarsh.cloud";

        private HttpClient GetClient()
        {
            var token = HttpContext.Session.GetString("token");
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public async Task<IActionResult> Queue()
        {
            var client = GetClient();

            var res = await client.GetAsync(baseUrl + "/doctor/queue");
            var data = await res.Content.ReadAsStringAsync();

            var list = JsonConvert.DeserializeObject<dynamic>(data);

            return View(list);
        }

        public IActionResult AddPrescription(int appointmentId)
        {
            ViewBag.Id = appointmentId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddPrescription(int appointmentId, string name, string dosage, string duration, string notes)
        {
            var client = GetClient();

            var obj = new
            {
                medicines = new[]
                {
                    new { name, dosage, duration }
                },
                notes
            };

            var json = JsonConvert.SerializeObject(obj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync(baseUrl + "/prescriptions/" + appointmentId, content);

            return RedirectToAction("Queue");
        }

        public IActionResult AddReport(int appointmentId)
        {
            ViewBag.Id = appointmentId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddReport(int appointmentId, string diagnosis, string testRecommended, string remarks)
        {
            var client = GetClient();

            var obj = new
            {
                diagnosis,
                testRecommended,
                remarks
            };

            var json = JsonConvert.SerializeObject(obj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync(baseUrl + "/reports/" + appointmentId, content);

            return RedirectToAction("Queue");
        }
    }
}

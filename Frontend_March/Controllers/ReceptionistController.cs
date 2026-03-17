using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;

namespace Clinic_Queue_Management_FrontendExam.Controllers
{
    public class ReceptionistController : Controller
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

        public async Task<IActionResult> Queue(string date)
        {
            var client = GetClient();

            if (string.IsNullOrEmpty(date))
                date = DateTime.Now.ToString("yyyy-MM-dd");

            var res = await client.GetAsync(baseUrl + "/queue?date=" + date);
            var data = await res.Content.ReadAsStringAsync();

            var list = JsonConvert.DeserializeObject<dynamic>(data);

            ViewBag.Date = date;
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var client = GetClient();

            var obj = new
            {
                status
            };

            var json = JsonConvert.SerializeObject(obj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(new HttpMethod("PATCH"), baseUrl + "/queue/" + id)
            {
                Content = content
            };

            await client.SendAsync(request);

            return RedirectToAction("Queue");
        }

        public async Task<IActionResult> TVDisplay(string date)
        {
            var client = GetClient();

            if (string.IsNullOrEmpty(date))
                date = DateTime.Now.ToString("yyyy-MM-dd");

            var res = await client.GetAsync(baseUrl + "/queue?date=" + date);
            var data = await res.Content.ReadAsStringAsync();

            var list = JsonConvert.DeserializeObject<dynamic>(data);

            return View(list);
        }
    }
}
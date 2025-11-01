using Cosmestic.Repo.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Cosmetic.WebApp.Controllers
{
    public class CosmeticInformationsController : Controller
    {
        private readonly string ApiEndPoint = "https://localhost:7287/api/";

        public async Task<IActionResult> IndexAsync()
        {
            using (var httpClient = new HttpClient())
            {
                #region Add Token to header of Request

                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;

                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                #endregion


                using (var response = await httpClient.GetAsync(ApiEndPoint + "CosmeticInformation"))

                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<List<CosmeticInformation>>(content);

                        if (result != null)
                        {
                            return View(result);
                        }
                    }
                }
            }

            return View(new List<CosmeticInformation>());
        }

        public async Task<IActionResult> Details(String id)
        {
            using (var httpClient = new HttpClient())
            {
                #region Add Token to header of Request

                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;

                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                #endregion
                using (var response = await httpClient.GetAsync(ApiEndPoint + "CosmeticInformation/" + id))

                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<CosmeticInformation>(content);

                        if (result != null)
                        {
                            return View(result);
                        }
                    }
                }
            }
            return View(new CosmeticInformation());
        }

        public async Task<IActionResult> DeleteQuickly(string id)
        {
            bool deleteStatus = false;
            using (var httpClient = new HttpClient())
            {
                #region Add Token to header of Request

                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;

                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                #endregion
                using (var response = await httpClient.DeleteAsync(ApiEndPoint + "CosmeticInformation/" + id))

                {
                    if (response.IsSuccessStatusCode)
                    {
                        deleteStatus = true;
                    }
                }
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CosmeticInformation model)
        {
            if (model == null)
                return BadRequest(new { message = "Invalid data" });

            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies["TokenString"];
                if (!string.IsNullOrEmpty(tokenString))
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenString);
                }

                var jsonContent = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(ApiEndPoint + "CosmeticInformation", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "CosmeticInformation created successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }

            TempData["ErrorMessage"] = "Failed to create CosmeticInformation.";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenString);

                var response = await httpClient.GetAsync(ApiEndPoint + "CosmeticInformation/" + id);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var CosmeticInformation = JsonConvert.DeserializeObject<CosmeticInformation>(content);
                    return View(CosmeticInformation);
                }
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CosmeticInformation model)
        {
            if (model == null)
                return BadRequest("Invalid data");

            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenString);

                var jsonContent = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                var response = await httpClient.PutAsync(ApiEndPoint + "CosmeticInformation/" + model.CosmeticId, jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(model);
        }
    }
}

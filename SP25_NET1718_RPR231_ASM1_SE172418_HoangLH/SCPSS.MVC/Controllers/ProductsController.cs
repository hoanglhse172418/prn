using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SCPSS.Repository.DBContext;
using SCPSS.Repository.Models;

namespace SCPSS.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private string APIEndPoint = "https://localhost:7243/api/";
        public ProductsController()
        {
        }

        public async Task<IActionResult> Index(string searchName, string searchManufacturer)
        {
            using (var client = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies["TokenString"];
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                using (var response = await client.GetAsync(APIEndPoint + "Product"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<List<Product>>(content);

                        if (result != null)
                        {
                            if (!string.IsNullOrEmpty(searchName))
                            {
                                result = result.Where(p => p.ProductName.Contains(searchName, System.StringComparison.OrdinalIgnoreCase)).ToList();
                            }

                            if (!string.IsNullOrEmpty(searchManufacturer))
                            {
                                result = result.Where(p => p.Manufacturer.Contains(searchManufacturer, System.StringComparison.OrdinalIgnoreCase)).ToList();
                            }

                            return View(result);
                        }
                    }
                }
            }
            return View(new List<Product>());
        }

        public async Task<List<SkinType>> GetSkinTypes()
        {
            var skinTypes = new List<SkinType>();
            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies["TokenString"];
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);
                using (var response = await httpClient.GetAsync(APIEndPoint + "SkinType"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        skinTypes = JsonConvert.DeserializeObject<List<SkinType>>(content);
                    }
                }
            }
            return skinTypes;
        }

        public async Task<IActionResult> Create()
        {
            ViewData["SkinTypeId"] = new SelectList(await this.GetSkinTypes(), "Id", "TypeName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            ViewData["SkinTypeId"] = new SelectList(await this.GetSkinTypes(), "Id", "TypeName", product.SkinTypeId);
            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies["TokenString"];
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);
                using (var response = await httpClient.PostAsJsonAsync(APIEndPoint + "Product", product))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                return View(product);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies["TokenString"];
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);
                using (var response = await httpClient.DeleteAsync(APIEndPoint + "Product/" + id))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            TempData["Error"] = "Failed to delete the product.";
            return RedirectToAction(nameof(Index));
        }
    }
}

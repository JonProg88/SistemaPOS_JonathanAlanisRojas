using Microsoft.AspNetCore.Mvc;
using POS_Web_MVC.Models;

namespace POS_Web_MVC.Controllers
{
    public class ProductosController : Controller
    {
        private readonly HttpClient _http;

        public ProductosController (IHttpClientFactory factory)
            => _http = factory.CreateClient();

        public async Task<IActionResult> Index(string search)
        {
            var url = $"http://localhost:5037/api/productos?search={search}";
            var productos = await _http
                .GetFromJsonAsync<List<ProductoVm>>(url);

            return View(productos);
        }

        public IActionResult Create()
            => View();

        [HttpPost]
        public async Task<IActionResult> Create(ProductoVm model)
        {
            await _http.PostAsJsonAsync("http://localhost:5037/api/productos", model);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var p = await _http.GetFromJsonAsync<ProductoVm>($"http://localhost:5037/api/productos/{id}");
            return View(p);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductoVm model)
        {
            await _http.PutAsJsonAsync($"http://localhost:5037/api/productos/{model.Id}", model);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            await _http.DeleteAsync($"http://localhost:5037/api/productos/{id}");
            return RedirectToAction("Index");
        }

    }
}

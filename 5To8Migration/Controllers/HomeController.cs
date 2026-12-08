using _5To8Migration.Models;
using _5To8Migration.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _5To8Migration.Controllers
{
    public class HomeController : Controller
    {
        IProduct repo;
        public HomeController(IProduct _repo)
        {
            this.repo = _repo;
        }   
        public async Task<IActionResult> Index()
        {
            var res= await this.repo.GetAllProducts();
            return View(res);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            await this.repo.AddProduct(product);
            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var rec = await this.repo.GetProductById(id);
            return View(rec);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            await this.repo.UpdateProduct(product);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            await this.repo.DeleteProduct(id);
            return RedirectToAction("Index");
        }
    }
}

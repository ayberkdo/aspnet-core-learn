using aspnet_test321.Repositories;
using aspnet_test321.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace aspnet_test321.Controllers
{
    public class CategoryController : Controller
    {


        private readonly CategoryRepository _categoryRepository;
        private readonly ProductRepository _productRepository;
        
        public CategoryController(CategoryRepository categoryRepository, ProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            var categories = _categoryRepository.GetList();

            return View(categories);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _categoryRepository.Add(model);
            return RedirectToAction("Index");
        }


        public IActionResult Update(int id)
        {
            var category = _categoryRepository.GetById(id);
            return View(category);
        }

        [HttpPost]
        public IActionResult Update(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _categoryRepository.Update(model);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetById(id);
            return View(category);
        }


        [HttpPost]
        public IActionResult Delete(CategoryModel model)
        {

            var products = _productRepository.GetList();
            if (products.Count(c => c.CategoryId == model.Id) > 0)
            {
                return RedirectToAction("Index");
            }

            _categoryRepository.Delete(model.Id);
            return RedirectToAction("Index");

        }
    }
}

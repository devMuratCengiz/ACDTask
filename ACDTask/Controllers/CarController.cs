using ACDTask.Business.Abstract.CarServices;
using ACDTask.Entity.Entities;
using ACDTask.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace ACDTask.Controllers
{
    public class CarController : Controller
    {
        private readonly ICarService _carService;

        public CarController(ICarService carService)
        {
            _carService = carService;
        }

        [RoleAuthorize("Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [RoleAuthorize("Admin")]
        [HttpPost]
        public IActionResult Create(Car car)
        {
            if (ModelState.IsValid)
            {
                _carService.TCreate(car);
                return RedirectToAction("Index","Home");
            }
            return View();
        }

        [RoleAuthorize("User")]
        public IActionResult Update(int id)
        {
            var value = _carService.TGetById(id);
            return View(value);
        }

        [RoleAuthorize("User")]
        [HttpPost]
        public IActionResult Update(Car car)
        {
            if (ModelState.IsValid)
            {
                _carService.TUpdate(car);
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [RoleAuthorize("Admin")]
        public IActionResult Delete(int id)
        {
            _carService.TDelete(id);
            return RedirectToAction("Index", "Home");
        }
    }
}

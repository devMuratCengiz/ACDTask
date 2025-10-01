using System.Diagnostics;
using ACDTask.Business.Abstract.CarServices;
using ACDTask.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace ACDTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICarService _carService;

        public HomeController(ICarService carService)
        {
            _carService = carService;
        }

        public IActionResult Index()
        {
            var values = _carService.TGetAll();
            return View(values);
        }

        [RoleAuthorize("Admin")]
        public IActionResult Details()
        {
            var values = _carService.TGetAll();
            return View(values);
        }

    }
}

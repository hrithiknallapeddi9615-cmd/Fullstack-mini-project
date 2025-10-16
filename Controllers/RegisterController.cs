using FormMVCProject.Data;
using FormMVCProject.Models;
using Microsoft.AspNetCore.Mvc;
namespace FormMVCProject.Controllers
{
    public class RegisterController : Controller
    {
        private readonly ApplicationDbContext _db;
        public RegisterController(ApplicationDbContext db)
        {
            _db=db;
        }
        public IActionResult Index()
        {
            var users =_db.Registers.ToList();
            return View(users);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Register reg)
        {
            if (ModelState.IsValid)
            {
                _db.Registers.Add(reg);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(reg);
        }
    }
}

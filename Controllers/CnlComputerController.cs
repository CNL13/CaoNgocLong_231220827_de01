using System.Diagnostics;
using CaoNgocLong_231220827_de01.Models;
using Microsoft.AspNetCore.Mvc;

namespace CaoNgocLong_231220827_de01.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _context = context;
        }

        public IActionResult CnlIndex()
        {
            var list = _context.CnlComputers.ToList();
            return View(list);  
        }

        public IActionResult CnlCreate()
        {
            return View();
        }

        public IActionResult CnlCreate(CnlComputer cnlComputer)
        {
            if (ModelState.IsValid)
            {
                _context.CnlComputers.Add(cnlComputer);
                _context.SaveChanges();
                return RedirectToAction("CnlIndex");
            }
            return View(cnlComputer);
        }

        public IActionResult CnlEdit(int id)
        {
            var cnlComputer = _context.CnlComputers.Find(id);
            if (cnlComputer == null)
            {
                return NotFound();
            }
            return View(cnlComputer);
        }

        [HttpPost] 
        public IActionResult CnlCreate(CnlComputer cnlComputer)
        {
            if (ModelState.IsValid)
            {
                _context.CnlComputers.Update(cnlComputer);
                _context.SaveChanges();
                return RedirectToAction("CnlIndex");
            }
            return View(cnlComputer);
        }

    public IActionResult CnlDetails(int id)
        {
            var cnlComputer = _context.CnlComputers.Find(id);
            if (cnlComputer == null)
            {
                return NotFound();
            }
            return View(cnlComputer);
        }
        public IActionResult CnlDelete(int id)
        {
            var cnlComputer = _context.CnlComputers.Find(id);
            
            return View(comp);
        }

        public IActionResult Cnldelete(int id ){
            var comp = _context.CnlComputers.Find(id);
            return View(comp);
        }

        [HttpPost, ActionName("CnlDelete")]
        public IActionResult CnlDeleteConfirmed(int id)
        {
            var cnlComputer = _context.CnlComputers.Find(id);
            if (cnlComputer == null)
            {
                return NotFound();
            }
            _context.CnlComputers.Remove(cnlComputer);
            _context.SaveChanges();
            return RedirectToAction("CnlIndex");
        }
}

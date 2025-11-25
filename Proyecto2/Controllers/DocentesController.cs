using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto2.Controllers
{
    public class DocentesController : Controller
    {
        // GET: DocentesController
        public ActionResult Index()
        {
            return View();
        }

        // GET: DocentesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: DocentesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DocentesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DocentesController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DocentesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DocentesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DocentesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

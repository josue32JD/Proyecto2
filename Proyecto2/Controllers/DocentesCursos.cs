using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto2.Controllers
{
    public class DocentesCursos : Controller
    {
        // GET: DocentesCursos
        public ActionResult Index()
        {
            return View();
        }

        // GET: DocentesCursos/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: DocentesCursos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DocentesCursos/Create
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

        // GET: DocentesCursos/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DocentesCursos/Edit/5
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

        // GET: DocentesCursos/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DocentesCursos/Delete/5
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

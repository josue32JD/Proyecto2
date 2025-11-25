using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto2.Controllers
{
    public class LogginController : Controller
    {
        // GET: LogginController
        public ActionResult Index()
        {
            return View();
        }

        // GET: LogginController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: LogginController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: LogginController/Create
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

        // GET: LogginController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: LogginController/Edit/5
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

        // GET: LogginController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: LogginController/Delete/5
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

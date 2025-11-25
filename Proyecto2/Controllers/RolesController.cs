using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto2.Controllers
{
    public class RolesController : Controller
    {
        // GET: RolesController
        public ActionResult Index()
        {
            return View();
        }

        // GET: RolesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: RolesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // GET: RolesController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.IdRol = id;
            return View();
        }

      
        // GET: RolesController/Delete/5
        public ActionResult Delete(int id)
        {
            ViewBag.IdRol = id;
            return View();
        }
    }
}

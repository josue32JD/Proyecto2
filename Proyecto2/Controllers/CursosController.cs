using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto2.Controllers
{
    public class CursosController : Controller
    {
        // GET: CursosController
        public ActionResult Index()
        {
            return View();
        }

        // GET: CursosController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.IdCurso = id;
            return View();
        }

        // GET: CursosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // GET: CursosController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.IdCurso = id;
            return View();
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto2.Controllers
{
    public class EstadisticasController : Controller
    {
        // GET: EstadisticasController
        public ActionResult Index()
        {
            return View();
        }

        // GET: EstadisticasController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: EstadisticasController/Create
        public ActionResult Create()
        {
            return View();
        }

        // GET: EstadisticasController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // GET: EstadisticasController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }
    }
}

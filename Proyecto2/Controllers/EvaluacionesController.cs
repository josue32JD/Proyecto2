using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto2.Controllers
{
    public class EvaluacionesController : Controller
    {
        // GET: EvaluacionesController
        public ActionResult Index()
        {
            return View();
        }

        // GET: EvaluacionesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: EvaluacionesController/Create
        public ActionResult Create(int idEstudiante)
        {
            // Cargar combos y datos
            ViewBag.idEstudiante = idEstudiante;

            return View();
        }

        // GET: EvaluacionesController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.IdEvaluacion = id;
            return View();
        }

        // GET: EvaluacionesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto2.Controllers
{
    public class BitacoraController : Controller
    {
        // GET: BitacoraController
        public ActionResult Index()
        {
            return View();
        }

        // GET: BitacoraController/Create
        public ActionResult Create()
        {
            return View();
        }
    }
}

using ArtGallery.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ArtGallery.Controllers.Client
{
    public class HomeClientController : Controller
    {
        private readonly IProductTblServices db;

        public HomeClientController()
        {
            db = new ProductTblServices();
        }
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Homepage()
        {
            return View();
        }
        

        // Menu Function Declare
        //[ChildActionOnly]
        public async  Task<ActionResult> MenuArtType ()
        {
            var Data = await db.DropArtType();

            ViewData["GetArtTypeMenu"] = Data;

            return PartialView("_PartialMenu",Data);
        }
    }
}
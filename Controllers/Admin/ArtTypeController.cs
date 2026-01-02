using ArtGallery.Entity.Model;
using ArtGallery.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace ArtGallery.Controllers.Admin
{
    public class ArtTypeController : Controller
    {
        private readonly IArtTypeServices db;

        public ArtTypeController()
        {
            db = new ArtTypeServices();
        }
        // GET: ArtType
        public ActionResult Index()
        {
            return View();
        }

        public void FillArtTypeList()
        {
            ViewData["ArtTypeList"] = db.GetByartTypeList();
        }

        // ArtTypeList
        public ActionResult ArtTypeList()
        {
            FillArtTypeList();
            return View();
        }


        // ArtTypeForm Page load
        [HttpGet]
        public ActionResult ArtTypeForm(int id = 0)
        {
            if (id > 0)
            {
                var Data = db.GetArtTypeId(id);
                if (Data != null)
                {
                    return View(new ArttypeTbl()
                    {
                        ArttypeId = Data.ArttypeId,
                        ArtTypeName = Data.ArtTypeName,

                    });
                }
            }
            return View();
        }

        // ArttypeForm Button Ki Client Event
        [HttpPost]
        public ActionResult ArtTypeForm(ArttypeTbl Model, int id = 0)
        {
            if (id > 0)
            {
                string Msg = db.UpdateArtType(id, new ArttypeTbl()
                {

                    ArtTypeName = Model.ArtTypeName,
                    CreateDate = System.DateTime.Now
                });
                return RedirectToAction("ArtTypeForm", new { Message =Msg });
            }
            else
            {
                string Msg = db.AddArtType(new ArttypeTbl()
                {

                    ArtTypeName = Model.ArtTypeName,
                    IsActive = true,
                    CreateDate = System.DateTime.Now,

                });
                return RedirectToAction("ArtTypeForm", new { Message = Msg });
            }
        
        }

        public ActionResult Delete(int id)
        {
            if (id > 0)
            {
                string Msg = db.DeleteArtType(id);
                return RedirectToAction("ArtTypeList", new { Message = Msg });

            }
            return RedirectToAction("ArtTypeList");
        }
    }
}
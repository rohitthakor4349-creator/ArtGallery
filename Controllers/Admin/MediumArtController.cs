using ArtGallery.Entity.Model;
using ArtGallery.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace ArtGallery.Controllers.Admin
{
    public class MediumArtController : Controller
    {
        private readonly IArtMediumTblServices db;

        public MediumArtController()
        {
          db = new  ArtMediumTblServices();
        }
        // GET: MediumArt
        public ActionResult Index()
        {
            return View();
        }

        public async Task FillArtMediumList()
        {
            ViewData["ArtMediumList"] = await db.GetByArtMediumList();
        }
        public async Task<ActionResult> ArtMediumList()
        {
            await FillArtMediumList();
            return View();
        }

        // Page load MediumArtForm
        [HttpGet]
        public async Task<ActionResult>  MediumArtForm(int id = 0)
        {
            if (id > 0)
            {
                var Data = await db.GetByArtMediumId(id);
                if (Data != null)
                {
                    return View(new ArtMediumTbl() {
                        
                        ArtMediumId = Data.ArtMediumId,
                        ArtMedium = Data.ArtMedium
                    });
                }
            }
            return View();
        }

        // Click Event 
        [HttpPost]
        public async Task<ActionResult>  MediumArtForm(ArtMediumTbl Model, int id = 0)
        {
            if (id > 0)
            {
                var Msg = await db.UpdateArtMedium(id, new ArtMediumTbl() {
                
                    ArtMedium = Model.ArtMedium,
                    CreateDate = DateTime.Now,
                });
                return RedirectToAction("MediumArtForm", new { Message = Msg });

            }
            else
            {
                var Msg = await db.AddArtMedium(new ArtMediumTbl()
                {
                    ArtMedium = Model.ArtMedium,
                    CreateDate = DateTime.Now,
                });
                return RedirectToAction("MediumArtForm", new { Message = Msg });
            }
        
        }

        public async Task<ActionResult> Delete(int id)
        {

            if (id > 0)
            {
                string Msg = await db.DeleteArtMedium(id);
                return RedirectToAction("ArtMediumList", new { Message = Msg });

            }
            return RedirectToAction("ArtMediumList");
        }
    }
}
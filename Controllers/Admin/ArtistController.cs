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
    public class ArtistController : Controller
    {
        private readonly IArtistTblServices db;

        public ArtistController()
        {
            db = new ArtistTblServices();
        }
        // GET: Artist
        public ActionResult Index()
        {
            return View();
        }

        public async Task FillArtistList()
        {
            ViewData["ArtistList"] = await db.GetByArtistList();
        }

        public async Task<ActionResult> ArtistList()
        {
           await FillArtistList();
            return View();
        }
        // Page load
        [HttpGet]
        public async Task<ActionResult> ArtistForm(int id = 0)
        {
            if (id > 0)
            {
                var Data = await db.GetByArtistId(id);
                if (Data != null)
                {
                    return View(new ArtistTbl()
                    {

                        ArtistId = Data.ArtistId,
                        ArtistName = Data.ArtistName,
                        Email = Data.Email,
                        Mobile = Data.Mobile,

                    });
                }
            }
            return View();
        }

        // Click Event

        [HttpPost]
        public async Task<ActionResult> ArtistForm(ArtistTbl Model, int id = 0)
        {
            if (id > 0)
            {
                var Msg = await db.UpdateArtist(id, new ArtistTbl()
                {

                    ArtistName = Model.ArtistName,
                    Email = Model.Email,
                    Mobile = Convert.ToInt64(Model.Mobile),
                    RegDate = System.DateTime.Now,

                });
                return RedirectToAction("ArtistForm", new { Message = Msg });
            }
            else
            {
                var Msg = await db.AddArtist(new ArtistTbl()
                {

                    ArtistName = Model.ArtistName,
                    Email = Model.Email,
                    Mobile = Model.Mobile,
                    RegDate = DateTime.Now,
                });
                return RedirectToAction("ArtistForm", new { Message = Msg });
            }
 
        }

        public async Task<ActionResult> Delete(int id)
        {
            if (id > 0)
            {
                string Msg = await db.DeleteArtist(id);
                return RedirectToAction("ArtistList", new { Message = Msg });

            }
            return RedirectToAction("ArtistList");
        }
    }
}
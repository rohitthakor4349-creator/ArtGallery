using ArtGallery.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ArtGallery.Controllers.Admin
{
    public class DashboardController : Controller
    {
        private readonly EntityDbContext db;

        public DashboardController()
        {
            db = new EntityDbContext();
        }

        // GET: Dashboard
        public ActionResult Index()
        {
            return View();
        }

        // Total Artist Function
        public async Task FillTotalArtist()
        {
            ViewBag.TotalArtist =await db.ArtistTbls.CountAsync();
        }

        // Total ArtType Function

        public  async Task FillTotalArtType()
        {
            ViewBag.TotalArtType = await db.arttypeTbls.CountAsync();
        }

        // Total ArtMedium Function

        public  async Task FillTotalArtMedium()
        {
            ViewBag.TotalArtMedium = await db.ArtMediumTbls.CountAsync(); 
        }

        // Total Enquirys Function

        public async Task FillTotalEnquiry()
        {
            ViewBag.TotalEnquiry = await db.enquiryTbls.CountAsync();
        }
        // Page Load 
        [HttpGet]
        public async Task<ActionResult> Dashboard()
        {
           await FillTotalArtist();
            await FillTotalArtType();
            await FillTotalArtMedium();
            await FillTotalEnquiry();
            return View();
        }
    }
}
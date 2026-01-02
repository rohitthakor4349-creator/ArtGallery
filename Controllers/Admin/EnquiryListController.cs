using ArtGallery.Entity.Model;
using ArtGallery.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ArtGallery.Controllers.Admin
{
    public class EnquiryListController : Controller
    {
        private readonly IEnquiryTblServices db;

        public EnquiryListController()
        {
            db = new EnquiryTblServices();
        }

       
        // GET: EnquiryList
        public ActionResult Index()
        {
            return View();
        }
        public async Task FillEnquiry()
        {
            ViewData["EnquiryList"]   = await db.GetByEnquiryList();
        }
        [HttpGet]
        public async Task<ActionResult> EnquiryListpage()
        {
            await FillEnquiry();

            return View();
        }
    }
}
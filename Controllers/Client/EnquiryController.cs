using ArtGallery.Entity.Model;
using ArtGallery.Models;
using ArtGallery.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI;

namespace ArtGallery.Controllers.Client
{
    public class EnquiryController : Controller
    {
        private readonly IEnquiryTblServices db;

        public EnquiryController()
        {
            db = new EnquiryTblServices();
        }

        public string MyProperty { get; set; }
        // GET: Enquiry
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult EnquiryForm(int id = 0)
        {
            EnquiryDTO model = new EnquiryDTO();
            model.ProductId = id;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> EnquiryForm(EnquiryDTO Model, int id = 0)
        {

            var Enquiryno = System.DateTime.Now.ToString("ddmmyyss");
            long inqNo = Convert.ToInt64(Enquiryno);

            if (id > 0)
            {
                var Msg = await db.UpdateEnquiry(id, new EnquiryTbl()
                {


                    EnquiryNo = Convert.ToInt64(Enquiryno),
                    Name = Model.Name,
                    Email = Model.Email,
                    Mobile = Model.Mobile,
                    Message = Model.Message,
                    IsActive = true,
                    EnquiryDate = System.DateTime.Now,
                });
                return RedirectToAction("EnquiryForm", new { Message = Msg });

            }
            else
            {


                string Msg = await db.AddEnquiry(new EnquiryTbl()
                {
                    ProductId = Model.ProductId,
                    EnquiryNo = inqNo,
                    Name = Model.Name,
                    Email = Model.Email,
                    Mobile = Model.Mobile,
                    Message = Model.Message,
                    IsActive = true,
                    EnquiryDate = System.DateTime.Now
                });

                return RedirectToAction("EnquiryForm", new { Message = Msg });
            }


        }
    }
}
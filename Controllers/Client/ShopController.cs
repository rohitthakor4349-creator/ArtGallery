using ArtGallery.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using ArtGallery.Entity.Model;
namespace ArtGallery.Controllers.Client
{
    public class ShopController : Controller
    {
        private readonly IProductTblServices db;

        public ShopController()
        {
            db = new ProductTblServices();
        }
        // GET: Shop
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> ShopPage(int id = 0)
        {


            if (id>0)
            {
                var Data = await db.GetShopPruduct(id);

                ViewData["GetProductData"] = Data;
            }
            

            
            return View();
        }

        public async Task<ActionResult> ProductDetail(int ProductId)
        {
            if (ProductId > 0)
            {
                var Data = await db.GetProductDetail(ProductId);
                return View(Data);
            }
           

            return View();
        }
    }
}
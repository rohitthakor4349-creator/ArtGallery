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

namespace ArtGallery.Controllers.Admin
{
    public class ProductController : Controller
    {
        private readonly IProductTblServices db;

        public ProductController()
        {
            db = new ProductTblServices();
        }
        // GET: Product
        public ActionResult Index()
        {
            return View();
        }


        public async Task FillDropArtist()
        {
            ViewData["ArtistList"] = await db.DropArtist();
        }
        public async Task FillDropArtType()
        {
            ViewData["ArtTypeList"] = await db.DropArtType();
        }
        public async Task FillDropArtMedium()
        {
            ViewData["ArtMediumList"] = await db.DropArtMedium();
        }
        public async Task FillProduct()
        {
            ViewData["ProductList"] = await db.GetProductList();
        }

        [HttpGet]
        public async Task<ActionResult> ProductList()
        {
          await  FillProduct();
            return View();
        }
        [HttpGet]
        public async Task<ActionResult> ProductForm(int id = 0)
        {
           await FillDropArtist();
            await FillDropArtType();
            await FillDropArtMedium();

            if (id > 0)
            {
                var Data = await db.GetproductId(id);
                if (Data != null)
                {
                    return View(new ProductDTO() {

                        Title = Data.Title,
                        Photo = Data.Photo,
                        Size = Data.Size,
                        ArtistId = Data.ArtistId,
                        ArtTypeId = Data.ArtTypeId,
                        ArtMediumId = Data.ArtMediumId,
                        SellingPrice = Data.SellingPrice,
                        Description = Data.Description,
                        CreateDate = System.DateTime.Now
                    });
                }
            }
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> ProductForm(ProductDTO Model, int id = 0)
        {

            if (Model.ImgUpload != null)
            {
                if (Model.ImgUpload.ContentLength > 0)
                {
                    Model.ImgUpload.SaveAs(Server.MapPath("~/img/" + Model.ImgUpload.FileName));
                    Model.Photo = "~/img/" + Model.ImgUpload.FileName;
                }
            }
            if (id > 0)
            {
                var Msg = await db.Updateproduct(id, new ProductTbl()
                {
                    Title = Model.Title,
                    Photo = Model.Photo,
                    Size = Model.Size,
                    ArtistId = Convert.ToInt32(Model.ArtistId),
                    ArtTypeId = Convert.ToInt32(Model.ArtTypeId),
                    ArtMediumId = Convert.ToInt32(Model.ArtMediumId),
                    SellingPrice = Convert.ToDecimal(Model.SellingPrice),
                    Description = Model.Description,
                    CreateDate = System.DateTime.Now
                });
                return RedirectToAction("ProductForm", new { Message = Msg });
            }
            else
            {
                var Msg = await db.Addproduct(new ProductTbl()
                {
                    Title = Model.Title,
                    Photo = Model.Photo,
                    Size = Model.Size,
                    ArtistId = Convert.ToInt32(Model.ArtistId),
                    ArtTypeId = Convert.ToInt32(Model.ArtTypeId),
                    ArtMediumId =Convert.ToInt32(Model.ArtMediumId),
                    SellingPrice = Convert.ToDecimal(Model.SellingPrice),
                    Description = Model.Description,
                    CreateDate = System.DateTime.Now

                });
                return RedirectToAction("ProductForm", new { Message = Msg });
            }
    
        }


        public async Task<ActionResult> Delete(int id)
        {
            if (id > 0)
            {
                string Msg = await db.DeleteProduct(id);

                return RedirectToAction("ProductList", new { Message = Msg });
            }
            await FillProduct();
            return RedirectToAction("ProductList");
        }
    }
}
using ArtGallery.Entity;
using ArtGallery.Entity.Model;
using ArtGallery.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ArtGallery.Services
{
    public interface IProductTblServices
    {
        Task<string> Addproduct(ProductTbl Model);
        Task<string> Updateproduct(int ProductId, ProductTbl Model);
        Task<string> DeleteProduct(int ProductId);
        Task<ProductTbl> GetproductId(int ProductId);
        Task<List<ProductTbl>> GetProductList();
        Task<List<SelectListItem>> DropArtist();
        Task<List<SelectListItem>> DropArtType();
        Task<List<SelectListItem>> DropArtMedium();
        Task<List<ProductTbl>> GetShopPruduct(int ArtTypeid);
        Task<ProductDTO> GetProductDetail(int ProductId);
    }
    public class ProductTblServices : IProductTblServices, IDisposable
    {
        private readonly EntityDbContext db;

        public ProductTblServices()
        {
            db = new EntityDbContext();
        }
        public async Task<string> Addproduct(ProductTbl Model)
        {
            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }
                var Data = await db.ProductTbls.Where(m => m.Title == Model.Title).FirstOrDefaultAsync();

                if (Data != null)
                {
                    return "Product Title is All Redy Exist";

                }
                db.ProductTbls.Add(Model);
                int row = await db.SaveChangesAsync();
                if (row > 0)
                {
                    return "SuccessFully Store Product Data";
                }
                else
                {
                    return "Something Wrong Data";
                }
            }
            catch (Exception Ex)
            {

                return Ex.ToString();
            }
        }

        public async Task<string> DeleteProduct(int ProductId)
        {
            try
            {
                if (ProductId == 0)
                {
                    return "ProductId is Null";
                }
                var Data = await db.ProductTbls.FindAsync(ProductId);
                if (Data == null)
                {
                    return "There Id Not Data Given Id";
                }
                db.ProductTbls.Remove(Data);
                int row = await db.SaveChangesAsync();
                if (row > 0)
                {
                    return "SuccessFully Delete Product Data";
                }
                else
                {
                    return "Something Wrong Data";
                }
            }
            catch (Exception Ex)
            {

                return Ex.ToString();
            }
        }



        public async Task<ProductTbl> GetproductId(int ProductId)
        {
            var Data = await db.ProductTbls.FindAsync(ProductId);

            if (Data != null)
            {
                return new ProductTbl();
            }
            return Data;
        }

        public async Task<List<ProductTbl>> GetProductList()
        {
            var Data = await db.ProductTbls.ToListAsync();

            if (Data == null)
            {
                return new List<ProductTbl>();
            }
            return Data;
        }

        public async Task<string> Updateproduct(int ProductId, ProductTbl Model)
        {
            try
            {
                if (ProductId == 0)
                {
                    return "ProductId is Null";
                }
                if (Model == null)
                {
                    return "Model is null";
                }
                var Data = await db.ProductTbls.FindAsync(ProductId);
                if (Data == null)
                {
                    return "There Id Not Data Given Id";
                }
                Data.Title = Model.Title;
                Data.Photo = Model.Photo;
                Data.Size = Model.Size;
                Data.ArtistId = Model.ArtistId;
                Data.ArtTypeId = Model.ArtTypeId;
                Data.ArtMediumId = Model.ArtMediumId;
                Data.SellingPrice = Model.SellingPrice;
                Data.Description = Model.Description;
                Data.CreateDate = System.DateTime.Now;

                int row = await db.SaveChangesAsync();
                if (row > 0)
                {
                    return "SuccessFully Update Product Data";
                }
                else
                {
                    return "Something Wrong Data";
                }
            }
            catch (Exception Ex)
            {

                return Ex.ToString();
            }
        }
        public void Dispose()
        {
            db.Dispose();
        }

        public async Task<List<SelectListItem>> DropArtist()
        {
            var Data = await db.ArtistTbls.ToListAsync();
            List<SelectListItem> List = new List<SelectListItem>();

            foreach (var item in Data)
            {
                List.Add(new SelectListItem() { Value = item.ArtistId.ToString(), Text = item.ArtistName });
            }
            return List;
        }

        public async Task<List<SelectListItem>> DropArtType()
        {
            var Data = await db.arttypeTbls.ToListAsync();

            List<SelectListItem> List = new List<SelectListItem>();

            foreach (var item in Data)
            {
                List.Add(new SelectListItem() { Value = item.ArttypeId.ToString(), Text = item.ArtTypeName });

            }
            return List;
        }

        public async Task<List<SelectListItem>> DropArtMedium()
        {
            var Data = await db.ArtMediumTbls.ToListAsync();

            List<SelectListItem> List = new List<SelectListItem>();

            foreach (var item in Data)
            {
                List.Add(new SelectListItem() { Value = item.ArtMedium.ToString(), Text = item.ArtMedium });
            }
            return List;
        }

        public async Task<List<ProductTbl>> GetShopPruduct(int ArtTypeid)
        {
            var Data = await db.ProductTbls.Where(m => m.ArtTypeId == ArtTypeid).ToListAsync();


            return Data;
        }

        public async Task<ProductDTO> GetProductDetail(int ProductId)
        {
            var Data = await (from p in db.ProductTbls
                              join arti in db.ArtistTbls on p.ArtistId equals arti.ArtistId
                              join artm in db.ArtMediumTbls on p.ArtMediumId equals artm.ArtMediumId
                              join att in db.arttypeTbls on p.ArtTypeId equals att.ArttypeId
                              where p.ProductId == ProductId
                              select new  ProductDTO
                              {
                                 Title=p.Title,
                                 Size = p.Size,
                                 Photo = p.Photo,
                                 SellingPrice = p.SellingPrice,
                                 Description = p.Description,
                                 ArtistName =  arti.ArtistName,
                                 Mobile = arti.Mobile,
                                 ArtMedium = artm.ArtMedium,
                                 ArtTypeName = att.ArtTypeName,
                                ProductId =  p.ProductId,
                              }).FirstOrDefaultAsync();

            return Data;
        }
    }
}
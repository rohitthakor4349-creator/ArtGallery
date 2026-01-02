using ArtGallery.Entity;
using ArtGallery.Entity.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace ArtGallery.Services
{
    public interface IArtMediumTblServices
    {

        Task<string> AddArtMedium(ArtMediumTbl Model);
        Task<string> DeleteArtMedium(int ArtMediumId);
        Task<string> UpdateArtMedium(int ArtMediumId, ArtMediumTbl Model);
        Task<ArtMediumTbl> GetByArtMediumId(int ArtMediumId);
        Task<List<ArtMediumTbl>> GetByArtMediumList();
    }

    public class ArtMediumTblServices : IArtMediumTblServices, IDisposable
    {
        private EntityDbContext db;

        public ArtMediumTblServices()
        {
            db = new EntityDbContext();
        }
        public async Task<string> AddArtMedium(ArtMediumTbl Model)
        {
            try
            {
                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.ArtMediumTbls.Where(m => m.ArtMedium == Model.ArtMedium).FirstOrDefaultAsync();
                if (Data != null)
                {
                    return "ArtMedium Name Is All Ready Exist";

                }
                db.ArtMediumTbls.Add(Model);
                int row = await db.SaveChangesAsync();
                if (row > 0)
                {
                    return "SuccessFully Store ArtMedium Data";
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

        public async Task<string> DeleteArtMedium(int ArtMediumId)
        {
            try
            {
                if (ArtMediumId == 0)
                {
                    return "ArtMediumId is null";
                }

                var Data = await db.ArtMediumTbls.FindAsync(ArtMediumId);
                if (Data == null)
                {
                    return "There Id Not Data Given Id";

                }
                db.ArtMediumTbls.Remove(Data);
                int row = await db.SaveChangesAsync();
                if (row > 0)
                {
                    return "SuccessFully Delete ArtMedium Data";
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



        public async Task<ArtMediumTbl> GetByArtMediumId(int ArtMediumId)
        {
            var Data = await db.ArtMediumTbls.FindAsync(ArtMediumId);
            if (Data == null)
            {
                return new ArtMediumTbl();
            }
            return Data;
        }

        public async Task<List<ArtMediumTbl>> GetByArtMediumList()
        {
           var Data = await db.ArtMediumTbls.ToListAsync();
            if (Data == null)
            {
                return new List<ArtMediumTbl>();
            }
            return Data;
        }

        public async Task<string> UpdateArtMedium(int ArtMediumId, ArtMediumTbl Model)
        {
            try
            {
                if (ArtMediumId == 0)
                {
                    return "ArtMediumId is null";
                }
                if (Model == null)
                {
                    return "Model Is NUll";
                }

                var Data = await db.ArtMediumTbls.FindAsync(ArtMediumId);
                if (Data == null)
                {
                    return "There Id Not Data Given Id";

                }
                Data.ArtMedium =  Model.ArtMedium;
                Data.CreateDate = System.DateTime.Now;
                int row = await db.SaveChangesAsync();
                if (row > 0)
                {
                    return "SuccessFully Update ArtMedium Data";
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
    }
}
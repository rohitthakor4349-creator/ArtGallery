using ArtGallery.Entity;
using ArtGallery.Entity.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ArtGallery.Services
{
    public interface IArtistTblServices
    {

        Task<string> AddArtist(ArtistTbl Model);
        Task<string> DeleteArtist(int ArtistId);
        Task<string> UpdateArtist(int ArtistId,ArtistTbl Model);
        Task<ArtistTbl> GetByArtistId(int ArtistId);
        Task<List<ArtistTbl>> GetByArtistList();
    }

    public class ArtistTblServices : IArtistTblServices, IDisposable
    {
        private readonly EntityDbContext db;

        public ArtistTblServices()
        {
            db = new EntityDbContext();
        }
        public async Task<string> AddArtist(ArtistTbl Model)
        {
            try
            {
                if (Model == null)
                {
                    return "Model is null";
                }
                var Data = await db.ArtistTbls.Where(m => m.ArtistName == Model.ArtistName).FirstOrDefaultAsync();

                if (Data != null)
                {
                    return "Artist Name is All Ready Exist";
                }

                db.ArtistTbls.Add(Model);
                int row = await db.SaveChangesAsync();

                if (row > 0)
                {
                    return "SuccessFully Store Artist Data";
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

        public async Task<string> DeleteArtist(int ArtistId)
        {
            try
            {
                if (ArtistId == 0)
                {
                    return "ArtistId is null";
                }
                var Data = await db.ArtistTbls.FindAsync(ArtistId);
                if (Data == null)
                {
                    return "There Id Not Data Given Id";
                }
                db.ArtistTbls.Remove(Data);
                int row = await db.SaveChangesAsync();

                if (row > 0)
                {
                    return "SuccessFully Dalete Artist Data";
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

      

        public async Task<ArtistTbl> GetByArtistId(int ArtistId)
        {
           var Data = await db.ArtistTbls.FindAsync(ArtistId);
            if (Data == null)
            {
                return new ArtistTbl();
            }
            return Data;
        }

        public async Task<List<ArtistTbl>> GetByArtistList()
        {
            var Data = await db.ArtistTbls.ToListAsync();

            if (Data == null)
            {
                return new List<ArtistTbl>();
            }
            return Data;
        }

        public async Task<string> UpdateArtist(int ArtistId, ArtistTbl Model)
        {
            try
            {
                if (ArtistId == 0)
                {
                    return "ArtistId is null";
                }
                if (Model ==  null)
                {
                    return "Model Is Null";
                }
                var Data = await db.ArtistTbls.FindAsync(ArtistId);
                if (Data == null)
                {
                    return "There Id Not Data Given Id";
                }
               Data.ArtistName = Model.ArtistName;
                Data.Email = Model.Email;
                Data.Mobile = Model.Mobile;
                Data.RegDate = System.DateTime.Now;
                int row = await db.SaveChangesAsync();

                if (row > 0)
                {
                    return "SuccessFully Update Artist Data";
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
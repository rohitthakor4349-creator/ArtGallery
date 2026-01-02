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
    public interface IEnquiryTblServices
    {
        Task<string> AddEnquiry(EnquiryTbl MOdel);
        Task<string> DeleteEnquiry(int EnquiryId);
        Task<string> UpdateEnquiry(int EnquiryId, EnquiryTbl MOdel);
        Task<EnquiryTbl> GetByEnquiryId(int EnquiryId);
        Task<List<EnquiryTbl>> GetByEnquiryList();
    }

    public class EnquiryTblServices : IEnquiryTblServices, IDisposable
    {
        private readonly EntityDbContext db;

        public EnquiryTblServices()
        {
            db = new EntityDbContext();
        }
        public async Task<string> AddEnquiry(EnquiryTbl MOdel)
        {
            try
            {
                if (MOdel == null)
                {
                    return "Model Is null";
                }
                db.enquiryTbls.Add(MOdel);

                int row = await db.SaveChangesAsync();

                if (row > 0)
                {
                    return "SuccessFully Store Enquiry Data";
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

        public async Task<string> DeleteEnquiry(int EnquiryId)
        {
            try
            {
                if (EnquiryId == 0)
                {
                    return "EnquiryId Is null";
                }
                var Data = await db.enquiryTbls.FindAsync(EnquiryId);
                if (Data == null)
                {
                    return "There EnquiryId Is Not Found";
                }
                int row = await db.SaveChangesAsync();

                if (row > 0)
                {
                    return "SuccessFully Delete Enquiry Data";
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



        public async Task<EnquiryTbl> GetByEnquiryId(int EnquiryId)
        {
            var Data = await db.enquiryTbls.FindAsync(EnquiryId);

            if (Data == null)
            {
                return new EnquiryTbl();
            }
            return Data;
        }

        public async Task<List<EnquiryTbl>> GetByEnquiryList()
        {
           var Data = await db.enquiryTbls.ToListAsync();
            if (Data == null)
            {
                return new  List<EnquiryTbl>();
            }
            return Data;
        }

        public async Task<string> UpdateEnquiry(int EnquiryId, EnquiryTbl MOdel)
        {
            try
            {
                if (EnquiryId == 0)
                {
                    return "EnquiryId Is null";
                }
                if (MOdel == null)
                {
                    return "Model Is null";
                }
                var Data = await db.enquiryTbls.FindAsync(EnquiryId);
                if (Data == null)
                {
                    return "There EnquiryId Is Not Found";
                }

                Data.Name = MOdel.Name;
                Data.Email = MOdel.Email;
                Data.Message = MOdel.Message;
                Data.IsActive = true;
                int row = await db.SaveChangesAsync();

                if (row > 0)
                {
                    return "SuccessFully Update Enquiry Data";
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
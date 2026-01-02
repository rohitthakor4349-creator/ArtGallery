using ArtGallery.Entity;
using ArtGallery.Entity.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ArtGallery.Services
{
    public interface IArtTypeServices
    {
        string AddArtType(ArttypeTbl Model);
        string UpdateArtType(int ArttypeId, ArttypeTbl Model);
        string DeleteArtType(int ArttypeId);
        ArttypeTbl GetArtTypeId(int ArttypeId);
        List<ArttypeTbl> GetByartTypeList();
    }
    public class ArtTypeServices : IArtTypeServices, IDisposable
    {
        private readonly EntityDbContext db;
        public ArtTypeServices() 
        {
            db = new EntityDbContext ();
        }
        public string AddArtType(ArttypeTbl Model)
        {
            try
            {
                if (Model == null)
                {
                    return "Model Is Null";
                }
                var Data = db.arttypeTbls.Where(m => m.ArtTypeName == Model.ArtTypeName).FirstOrDefault();

                if (Data != null)
                {
                    return "ArtType Name Is All Ready Exist";
                }
                db.arttypeTbls.Add(Model);
                int Row = db.SaveChanges();
                if (Row > 0)
                {
                    return "SuccessFully Store ArttypeName Data";
                }
                else
                {
                    return "Something Wrong in Database";
                }
            }
            catch (Exception Ex)
            {

                return Ex.ToString();
            }
        }

        public string DeleteArtType(int ArttypeId)
        {
            try
            {
                if (ArttypeId == 0)
                {
                    return "artytypeId Is Null";
                }

                var DData = db.arttypeTbls.Find(ArttypeId);
                if (DData == null)
                {
                    return "There Id Not Data Given Id";
                }
                db.arttypeTbls.Remove(DData);
                int Row = db.SaveChanges();
                if (Row > 0)
                {
                    return "SuccessFully Delete Arttype Data";
                }
                else
                {
                    return "Something Wrong in Database";
                }
            }
            catch (Exception Ex)
            {

                return Ex.ToString();
            }
        }

     

        public ArttypeTbl GetArtTypeId(int ArttypeId)
        {
           return db.arttypeTbls.Find(ArttypeId);

        }

        public List<ArttypeTbl> GetByartTypeList()
        {
            return db.arttypeTbls.ToList();
        }

        public string UpdateArtType(int ArttypeId, ArttypeTbl Model)
        {
            try
            {
                if (ArttypeId == 0)
                {
                    return "artytypeId Is Null";
                }
                if (Model == null)
                {
                    return "<script>alert('Model Is Null')</script>";
                }
                var Data = db.arttypeTbls.Where(m => m.ArtTypeName == Model.ArtTypeName).FirstOrDefault();

                if (Data != null)
                {
                    return "<script>alert('ArtypeName Is All Ready Exits')</script>";
                }

                var UData = db.arttypeTbls.Find(ArttypeId);
                if (UData == null)
                {
                    return "<script>alert('There Id Not Data Given Id')</script>";
                }
                UData.ArtTypeName = Model.ArtTypeName;
                UData.CreateDate = System.DateTime.Now;
                int Row = db.SaveChanges();
                if (Row > 0)
                {
                    return "<script>alert('SuccessFully Delete Arttype Data')</script>";
                }
                else
                {
                    return "<script>alert('Something Wrong in Database')</script>";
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
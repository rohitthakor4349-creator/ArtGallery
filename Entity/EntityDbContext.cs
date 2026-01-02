using ArtGallery.Entity.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ArtGallery.Entity
{
    public class EntityDbContext : DbContext
    {
        public EntityDbContext() : base("dbcon")
        {

        }

        public DbSet<ArttypeTbl> arttypeTbls { get; set; }
        public DbSet<ArtistTbl> ArtistTbls { get; set; }
        public DbSet<ArtMediumTbl> ArtMediumTbls { get; set; }
        public DbSet<ProductTbl> ProductTbls { get; set; }
        public DbSet<EnquiryTbl> enquiryTbls { get; set; }
    }
}
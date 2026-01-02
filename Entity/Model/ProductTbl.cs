using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ArtGallery.Entity.Model
{
    [Table("ProductTbl")]
    public class ProductTbl
    {
        [Key]
        public int ProductId { get; set; }
        public string Title { get; set; }
        public string Photo { get; set; }
        public string Size { get; set; }
        public int ArtistId { get; set; }
        public int ArtTypeId { get; set; }
        public int ArtMediumId { get; set; }
        public decimal SellingPrice { get; set; }
        public string Description { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
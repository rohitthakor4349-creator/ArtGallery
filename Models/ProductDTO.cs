using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace ArtGallery.Models
{
    public class ProductDTO
    {
        public int ProductId { get; set; }
        public string Title { get; set; }
        public string Photo { get; set; }
        public HttpPostedFileBase ImgUpload { get; set; }
        public string Size { get; set; }
        public int ArtistId { get; set; }
        public int ArtTypeId { get; set; }
        public int ArtMediumId { get; set; }
        public decimal SellingPrice { get; set; }
        public string Description { get; set; }
        public DateTime CreateDate { get; set; }

        public string ArtMedium { get; set; }
        public long Mobile { get; set; }
        public string ArtTypeName { get; set; }
        public string ArtistName { get; set; }
    }
}
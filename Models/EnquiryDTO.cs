using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ArtGallery.Models
{
    public class EnquiryDTO
    {
        public int EnquiryId { get; set; }
        public int ProductId { get; set; }
        public long EnquiryNo { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public long Mobile { get; set; }
        public string Message { get; set; }
        public bool IsActive { get; set; }
        public DateTime EnquiryDate { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ArtGallery.Entity.Model
{
    [Table("EnquiryTbl")]
    public class EnquiryTbl
    {
        [Key]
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
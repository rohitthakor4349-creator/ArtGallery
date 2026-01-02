using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ArtGallery.Entity.Model
{
    [Table("ArtistTbl")]
    public class ArtistTbl
    {
        [Key]
        public int ArtistId { get; set; }
        public string ArtistName { get; set; }
        public string Email { get; set; }
        public long Mobile { get; set; }
        public DateTime RegDate { get; set; }
    }
}
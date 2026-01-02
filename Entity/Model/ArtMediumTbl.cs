using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ArtGallery.Entity.Model
{
    [Table("ArtMediumTbl")]
    public class ArtMediumTbl
    {
        [Key]
        public int ArtMediumId { get; set; }

        public string ArtMedium { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
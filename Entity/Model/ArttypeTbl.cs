using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ArtGallery.Entity.Model
{
    [Table("ArttypeTbl")]
    public class ArttypeTbl
    {
        [Key]

        public int ArttypeId { get; set; }
        public string ArtTypeName { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
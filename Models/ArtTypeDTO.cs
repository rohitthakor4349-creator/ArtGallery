using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ArtGallery.Models
{
    public class ArtTypeDTO
    {
        public int ArtTypeId { get; set; }
        public string ArtTypeName  { get; set; }

        public bool IsActive { get; set; }
        public DateTime CrateDate { get; set; }
    }
}
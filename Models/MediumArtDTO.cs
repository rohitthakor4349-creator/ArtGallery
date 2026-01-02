using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ArtGallery.Models
{
    public class MediumArtDTO
    {
        public int ArtMediumId { get; set; }

        public string ArtMedium { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ArtGallery.Models
{
    public class ArtistDTO
    {
        public int ArtistId { get; set; }
        public string ArtistName { get; set; }
        public string Email { get; set; }
        public string Mobile  { get; set; }
        public DateTime  RegDate { get; set; }
    }
}
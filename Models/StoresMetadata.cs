using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookWebApplication.Models
{
    public class StoresMetadata
    {
        [Display(Name = "Название магазина")]
        public string Name { get; set; }

        [Display(Name = "Адрес магазина")]
        public string Address { get; set; }
    }

    [MetadataType(typeof(StoresMetadata))]
    public partial class Stores
    {
        
    }
}
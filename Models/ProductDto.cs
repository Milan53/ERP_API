using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ERP_API.Models
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; }
    }
}
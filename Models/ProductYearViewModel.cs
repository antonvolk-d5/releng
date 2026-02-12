using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
//using Microsoft.Build.Tasks;

namespace releng.Models
{
    public class ProductYearViewModel
    {
        public List<Product>? Products { get; set; }
        public SelectList? Years { get; set; }
        public string? ProductYear { get; set; }
        public string? SearchString { get; set; }
    }
}

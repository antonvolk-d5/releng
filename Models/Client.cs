using Microsoft.AspNetCore.Mvc.Rendering;
using releng.Areas.Identity.Data;
using System.Collections.Generic;
namespace releng.Models
{
    public class Client
    {
        public int Id { get; set; }
        public List<User>? users { get; set; }
        public List<Product>? products { get; set; }
        public List<Order>? orders { get; set; }
        public List<Role>? roles { get; set; }
        public List<Category>? categories { get; set; }
    }
}

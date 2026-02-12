using Microsoft.AspNetCore.Mvc.Rendering;
using releng.Areas.Identity.Data;
using System.Collections.Generic;
//using Microsoft.Build.Tasks;

namespace releng.Models
{
    public class UserRoleViewModel
    {
        public List<User>? Users { get; set; }
        public SelectList? Roles { get; set; }
        public string? UserRole { get; set; }
        public string? SearchString { get; set; }
    }
}

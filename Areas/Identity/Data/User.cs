using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
//using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using releng.Models;

namespace releng.Areas.Identity.Data
{
    public class User : IdentityUser
    {
        //[PersonalData]
        public int Id { get; set; }
        [PersonalData]
        public string Email { get; set; }
        [PersonalData]
        public string Login { get; set; }
        [PersonalData]
        public string Passwd { get; set; }
        [PersonalData]
        [DataType(DataType.Date)]
        public DateTime RegDate { get; set; }//Дата регистрации на сайте
        [PersonalData]
        public DateTime? LastLoginDate { get; set; }//Дата последнего входа
        [PersonalData]
        public int RoleId { get; set; }//роль пользователя
        [PersonalData]
        public RecipientAddress? Address { get; set; } //адрес получателя
        //public User() { }
        //public User(int id, string email, string login, string passwd, int roleId)
        //{
        //    Id = id;
        //    Email = email;
        //    Login = login;
        //    Passwd = passwd;
        //    RegDate = DateTime.Today;
        //    RoleId = 3;
        //}
    }
}

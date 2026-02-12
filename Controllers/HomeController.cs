using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using releng.Areas.Identity.Data;
using releng.Data;
using releng.Models;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace releng.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly relengContext _context;

        public HomeController(relengContext context)
        {
            _context = context;
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
        // GET: Sessions
        public async Task<IActionResult> Index()
        {
            var _users = from p_1 in _context.User
                         select p_1;
            var _products = from p_2 in _context.Product
                            select p_2;
            var _orders = from p_3 in _context.Order
                          select p_3;
            var _roles = from p_4 in _context.Role
                         select p_4;
            var _categories = from p_5 in _context.Category
                              select p_5;

            var clientVM = new Client
            {
                users = await _users.ToListAsync(),
                products = await _products.ToListAsync(),
                orders = await _orders.ToListAsync(),
                roles = await _roles.ToListAsync(),
                categories = await _categories.ToListAsync()
            };

            return View(clientVM);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public async Task<IActionResult> ProductDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Users/Create
        public IActionResult Login()
        {
            return View();
        }

        // POST: OrderStatus/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login([Bind("Id,Email,Login,Passwd,RegDate,LastLoginDate,RoleId")] User userOut)
        {
            List<User> _user = new List<User>();
            var users = from m in _context.User select m;
            foreach (var u in users)
            {
                _user.Add(u);
            }
            // находим пользователя 
            User? user = _user.FirstOrDefault(u => u.Login == userOut.Login && u.Passwd == userOut.Passwd);
            if (user is null) return NotFound();
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Login) };
            // создаем JWT-токен
            var jwt = new JwtSecurityToken(
                    issuer: AuthOptions.ISSUER,
                    audience: AuthOptions.AUDIENCE,
                    claims: claims,
                    expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(0.5)),
                    signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));
            var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);

            // формируем ответ
            var response = new
            {
                access_token = encodedJwt,
                username = user.Login
            };
            return Json(response);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
//using Microsoft.Build.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic;
using releng.Areas.Identity.Data;
using releng.Data;
using System;
using System.Linq;
namespace releng.Models
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, string testUserPw)
        {
            using (var context = new relengContext(
                serviceProvider.GetRequiredService<DbContextOptions<relengContext>>()))
            {
                // For sample purposes seed both with the same password.
                // Password is set with the following:
                // dotnet user-secrets set SeedUserPW <pw>
                // The admin user can do anything

                //var adminID = await EnsureUser(serviceProvider, testUserPw, "admin@contoso.com");
                //await EnsureRole(serviceProvider, adminID, Constants.ContactAdministratorsRole);

                //// allowed user can create and edit contacts that they create
                //var managerID = await EnsureUser(serviceProvider, testUserPw, "manager@contoso.com");
                //await EnsureRole(serviceProvider, managerID, Constants.ContactManagersRole);

                //SeedDB(context, adminID);
            }
        }

        private static async Task<string> EnsureUser(IServiceProvider serviceProvider,
                                                    string testUserPw, string UserName)
        {
            var userManager = serviceProvider.GetService<UserManager<User>>();

            var user = await userManager.FindByNameAsync(UserName);
            if (user == null)
            {
                user = new User
                {
                    UserName = UserName,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user, testUserPw);
            }

            if (user == null)
            {
                throw new Exception("The password is probably not strong enough!");
            }

            return user.Id.ToString();
        }

        private static async Task<IdentityResult> EnsureRole(IServiceProvider serviceProvider,
                                                                      string uid, string role)
        {
            var roleManager = serviceProvider.GetService<RoleManager<IdentityRole>>();

            if (roleManager == null)
            {
                throw new Exception("roleManager null");
            }

            IdentityResult IR;
            if (!await roleManager.RoleExistsAsync(role))
            {
                IR = await roleManager.CreateAsync(new IdentityRole(role));
            }

            var userManager = serviceProvider.GetService<UserManager<User>>();

            //if (userManager == null)
            //{
            //    throw new Exception("userManager is null");
            //}

            var user = await userManager.FindByIdAsync(uid);

            if (user == null)
            {
                throw new Exception("The testUserPw password was probably not strong enough!");
            }

            IR = await userManager.AddToRoleAsync(user, role);

            return IR;
        }
        //public static void SeedDB(relengContext context, string adminID)
        //{
        //    if (context.Contact.Any())
        //    {
        //        return;   // DB has been seeded
        //    }

        //    context.Contact.AddRange(
        //        new Contact
        //        {
        //            Name = "Debra Garcia",
        //            Address = "1234 Main St",
        //            City = "Redmond",
        //            State = "WA",
        //            Zip = "10999",
        //            Email = "debra@example.com",
        //            Status = ContactStatus.Approved,
        //            OwnerID = adminID
        //        }
        //    );
        //}

        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new relengContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<relengContext>>()))
            {
                if (context.Product.Any() || context.Role.Any() || context.Category.Any() || context.OrderStatus.Any() || context.ProductStatus.Any())
                {
                    return;   // DB has been seeded
                }
                context.Product.AddRange(
                    new Product
                    {
                        Article = 0000001,
                        Nominal = "Пол копейки",
                        Year = 1928,
                        Grade = "UNC",
                        Ruler = "USSR",
                        Description="Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000001-01.jpg",
                        Price = 10001
                    },
                    new Product
                    {
                        Article = 0000002,
                        Nominal = "20 копеек",
                        Year = 1921,
                        Grade = "XF",
                        Ruler = "USSR",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000002-01.jpg",
                        Price = 10002
                    },
                    new Product
                    {
                        Article = 0000003,
                        Nominal = "1 рубль",
                        Year = 1899,
                        Grade = "MS65",
                        Ruler = "N2",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000003-01.jpg",
                        Price = 10003
                    }, 
                    new Product
                    {
                        Article = 0000004,
                        Nominal = "1 рубль",
                        Year = 1899,
                        Grade = "MS65",
                        Ruler = "N2",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000004-01.jpg",
                        Price = 10004
                    }, 
                    new Product
                    {
                        Article = 0000005,
                        Nominal = "1/2 копейки",
                        Year = 1882,
                        Grade = "XF",
                        Ruler = "A3",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000005-01.jpg",
                        Price = 10005
                    }, 
                    new Product
                    {
                        Article = 0000006,
                        Nominal = "2 копейки",
                        Year = 1916,
                        Grade = "MS64BN",
                        Ruler = "N2",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000006-01.jpg",
                        Price = 10006
                    }, 
                    new Product
                    {
                        Article = 0000007,
                        Nominal = "1 рубль",
                        Year = 1921,
                        Grade = "UNC",
                        Ruler = "USSR",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000007-01.jpg",
                        Price = 10007
                    }, 
                    new Product
                    {
                        Article = 0000008,
                        Nominal = "1/4 копейки",
                        Year = 1899,
                        Grade = "UNC",
                        Ruler = "N2",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000008-01.jpg",
                        Price = 10008
                    },
                    new Product
                    {
                        Article = 0000009,
                        Nominal = "25 рублей",
                        Year = 2022,
                        Grade = "UNC",
                        Ruler = "RF",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000009-01.jpg",
                        Price = 10009
                    }, 
                    new Product
                    {
                        Article = 0000010,
                        Nominal = "Пол копейки",
                        Year = 1928,
                        Grade = "UNC",
                        Ruler = "USSR",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000010-01.jpg",
                        Price = 10010
                    }, 
                    new Product
                    {
                        Article = 0000011,
                        Nominal = "1/2 копейки",
                        Year = 1899,
                        Grade = "UNC",
                        Ruler = "N2",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000011-01.jpg",
                        Price = 10011
                    }, 
                    new Product
                    {
                        Article = 0000012,
                        Nominal = "Годовой набор СПМД",
                        Year = 2024,
                        Grade = "UNC",
                        Ruler = "RF",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000012-01.jpg",
                        Price = 10012
                    }, 
                    new Product
                    {
                        Article = 0000013,
                        Nominal = "15 копеек",
                        Year = 1921,
                        Grade = "XF",
                        Ruler = "USSR",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000013-01.jpg",
                        Price = 10013
                    }, 
                    new Product
                    {
                        Article = 0000014,
                        Nominal = "1/2 копейки",
                        Year = 1893,
                        Grade = "MS63BN",
                        Ruler = "N2",
                        Description = "Монета высокой степени сохранности, оч редкая",
                        CategoryId = 1,
                        ImgMain = "img/0000014-01.jpg",
                        Price = 10014
                    }

                );
                context.Role.AddRange(
                    new Role
                    {
                        Name = "root"
                    },
                    new Role
                    {
                        Name = "manager"
                    },
                    new Role
                    {
                        Name = "user"
                    },
                    new Role
                    {
                        Name = "banned"
                    }
                );
                context.Category.AddRange(
                    new Category
                    {
                        Name = "coins"
                    },
                    new Category
                    {
                        Name = "bunknotes"
                    },
                    new Category
                    {
                        Name = "tools"
                    }
                );
                context.OrderStatus.AddRange(
                    new OrderStatus
                    {
                        Name = "accepted"
                    },
                    new OrderStatus
                    {
                        Name = "processing"
                    },
                    new OrderStatus
                    {
                        Name = "shipped"
                    },
                    new OrderStatus
                    {
                        Name = "delivered"
                    },
                    new OrderStatus
                    {
                        Name = "received"
                    },
                    new OrderStatus
                    {
                        Name = "return"
                    }
                );
                context.ProductStatus.AddRange(
                    new ProductStatus { 
                        Name = "on sale"
                    },
                    new ProductStatus
                    {
                        Name = "moderation"
                    },
                    new ProductStatus
                    {
                        Name = "reservation"
                    },
                    new ProductStatus
                    {
                        Name = "sold"
                    }
                );
                context.SaveChanges();
            }
        }
    }
}

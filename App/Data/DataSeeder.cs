using App.Models;

namespace WebApp.Data
{


    public class DataSeeder
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private readonly KhaataDbContext _context;

        public DataSeeder(KhaataDbContext context,
            IWebHostEnvironment env,
            IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        public async Task Seed()
        {
            await _context.Database.EnsureCreatedAsync();

            //Adding User Data 
            if (!_context.Users.Any())
            {
                var temp = new List<User>
                {
                    new User
                    {
                        Name = "Imran",
                        Username = "17192",
                        GrandBalance = 0,
                        IsActive = true,


                    },
                    new User
                    {
                        Name = "Waqar Kabir",
                        Username = "72083",
                        GrandBalance = 0,
                        IsActive = true,


                    },
                    new User
                    {
                        Name = "Waseem",
                        Username = "12345",
                        GrandBalance = 0,
                        IsActive = true,


                    },

                };

                //var path = Path.Combine(_env.ContentRootPath, "Data/SeedData/users-data.json");
                //var json = File.ReadAllText(path);
                //var temp = JsonConvert.DeserializeObject<IEnumerable<User>>(json);
                //foreach (var user in temp)
                //{
                //    var result = await _userManager.CreateAsync(new User
                //    {
                //        Created = DateTime.Now,
                //        UserName = user.UserName,
                //        FirstName = user.FirstName,
                //        LastName = user.LastName,
                //        IsActive = true,
                //        Email = user.Email,
                //    }, "password");
                //}

                _context.Users.AddRange(temp);

            }

            await _context.SaveChangesAsync();

            //var adminUser = await _userManager.FindByNameAsync(_config["AppSettings:Administrator"]);
            ////if (adminUser != null)
            ////{
            ////    var isExists = await _userManager.IsInRoleAsync(adminUser, RegisteredRoles.Administrator);
            ////    if (!isExists)
            ////    {
            ////        await _userManager.AddToRoleAsync(adminUser, RegisteredRoles.Administrator);
            ////    }
            ////}

            //await _context.SaveChangesAsync();
        }
    }
}

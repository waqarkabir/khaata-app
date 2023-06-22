using App.Models;
using App.Repositories;
using App.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace WebApp.Areas.Admin.ViewComponents
{
    public class KhaataListViewComponent : ViewComponent
    {
        private readonly IConfiguration _config;
        private readonly KhaataDbContext _context;


        public KhaataListViewComponent(IConfiguration config, KhaataDbContext context)
        {
            _config = config;
            _context = context;
        }


        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = await GetItemsAsync();
            //Console.WriteLine("entered Invoke Async");
            return View(items);
        }
        private async Task<KhaataViewModel> GetItemsAsync()
        {
            khaataRepository khaatarepository = new khaataRepository(_config);

            DataTable table = khaatarepository.fetchKhaata();

            KhaataViewModel khaata = new();

            khaata.khaataList = table;
            khaata.userlist = await _context.Users.Where(a => a.IsActive == true).ToListAsync();

            Console.WriteLine(table.Rows[0][0].ToString());
            
            return khaata;
            
        }
    }
}

using App.Models;
using App.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace App.Controllers
{
    public class TransactionController : Controller
    {
        public KhaataDbContext _dbcontext { get; set; }

        public TransactionController(KhaataDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new MajorTransactionViewModel();

            var userVM = _dbcontext.Users.Where(a => a.IsActive == true).Select(p => new UserViewModel
            {
                BilledUser = p,
                IsSelected = false,

            }).ToList();

            var userlist = _dbcontext.Users.Where(a => a.IsActive == true).Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Name.ToString(),
            }).ToList();

            model.BilledUsers = userVM;
            model.UserList = userlist;

            //model.BilledUsers
            return View(model);
        }


        [HttpPost]
        public IActionResult Index(MajorTransactionViewModel model)
        {
            _dbcontext.MajorTransactions.Add(new MajorTransaction
            {
                Amount = model.Amount,
                BillDate = model.BillDate,
                TransactionDate = DateTime.Now,
                Remarks = model.Remarks,
                Users = model.BilledUsers.Where(a => a.IsSelected == true).Select(p => new User()
                {
                    Id = p.BilledUser.Id,
                    Name = p.BilledUser.Name,
                    Id = p.BilledUser.Id,
                    Id = p.BilledUser.Id,
                    Id = p.BilledUser.Id,

                }).ToList()
            });

            return RedirectToAction("Index");
        }


    }
}

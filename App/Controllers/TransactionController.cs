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

            }).OrderBy(p => p.BilledUser.Name).ToList();

            var userlist = _dbcontext.Users.Where(a => a.IsActive == true).Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Name,
            }).OrderBy(p => p.Text).ToList();

            model.BilledUsers = userVM;
            model.UserList = userlist;

            //model.BilledUsers
            return View(model);
        }


        [HttpPost]
        public IActionResult Index(MajorTransactionViewModel model)
        {
            var newtransaction = _dbcontext.MajorTransactions.Add(new MajorTransaction
            {
                Amount = model.Amount,
                BillDate = model.BillDate,
                TransactionDate = DateTime.Now,
                Remarks = model.Remarks,
                PaidBy = _dbcontext.Users.First(p => p.Id == model.PaidBy).Id,
            });
            _dbcontext.SaveChanges();

            var usercount = model.BilledUsers.Where(p => p.IsSelected == true).Count();
            var perpersonshare = model.Amount / usercount;

            //insert each transaction in user transaction
            foreach (var item in model.BilledUsers)
            {
                var user = _dbcontext.Users.First(u => u.Id == item.BilledUser.Id);
                var creditamount = newtransaction.Entity.PaidBy == item.BilledUser.Id ? model.Amount : 0;
                var debitamount = item.IsSelected ? perpersonshare : 0;
                if (item.IsSelected || newtransaction.Entity.PaidBy == item.BilledUser.Id)
                {
                    var newusertransaction = _dbcontext.UserTransactions.Add(new UserTransaction()
                    {
                        user = user,
                        MajortransactionId = newtransaction.Entity.Id,
                        Debit = debitamount,
                        Credit = creditamount,
                        Balance = creditamount - perpersonshare,
                    });

                    //Now update the Grand balance in user table
                    user.GrandBalance = user.GrandBalance + newusertransaction.Entity.Balance;
                    _dbcontext.Users.Update(user);
                    _dbcontext.SaveChanges();
                }
            }


            return RedirectToAction("Index");
        }


        public async Task<string> TotalData()
        {
            

            return "";
        }

    }
}

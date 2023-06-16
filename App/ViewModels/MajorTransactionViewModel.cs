using App.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace App.Models
{
    public class MajorTransactionViewModel
    {
        public int Id { get; set; }
        public string Remarks { get; set; }
        public decimal Amount { get; set; }
        public int PaidBy { get; set; }
        public DateTime BillDate { get; set; }
        public IEnumerable<UserViewModel> BilledUsers { get; set; }

        public IEnumerable<SelectListItem> UserList { get; set; }


    }
}

namespace App.Models
{
    public class MajorTransaction
    {
        public int Id { get; set; }
        public string Remarks { get; set; }
        public decimal Amount { get; set; }
        public User PaidBy { get; set; }
        public DateTime BillDate { get; set; }
        public DateTime TransactionDate { get; set; }
        public List<UserTransaction> Users { get; set; }
    }
}

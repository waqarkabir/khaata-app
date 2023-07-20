namespace App.Models
{
    public class MajorTransaction
    {
        public int Id { get; set; }
        public string Remarks { get; set; }
        public decimal Amount { get; set; }
        public int PaidBy { get; set; }
        public DateTime BillDate { get; set; }
        public string IPAddress { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}

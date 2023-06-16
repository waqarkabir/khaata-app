namespace App.Models
{
    public class UserTransaction
    {
        public int Id { get; set; }
        public int MajortransactionId { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public decimal? Balance { get; set; }
        public User user { get; set; }

    }
}

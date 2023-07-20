using System.ComponentModel.DataAnnotations;

namespace App.Models
{
    public record User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
        public string Username { get; set; }

        public string Password { get; set; }

        public decimal GrandBalance { get; set; }
        public bool IsActive { get; set; }
    }
}

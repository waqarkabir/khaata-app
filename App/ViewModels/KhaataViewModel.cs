using App.Models;
using System.Data;

namespace App.ViewModels
{
    public class KhaataViewModel
    {
        public IEnumerable<User> userlist { get; set; }

        public DataTable khaataList { get; set; }
    }
}

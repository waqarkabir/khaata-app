namespace App.Repositories
{
    public class IRepository
    {
        public IConfiguration _config { get; set; }

        public IRepository(IConfiguration config)
        {
            _config = config;
        }

    }
}

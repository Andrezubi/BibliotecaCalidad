using EjemploBDDReqnRoll.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace EjemploBDDReqnRoll.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration configuration;
        private readonly ClienteRepository repo;

        public DataTable ClienteDataTable { get; set; } = new DataTable();

        public IndexModel(IConfiguration configuration)
        {
            this.configuration = configuration;
            this.repo = new ClienteRepository(configuration.GetConnectionString("MySqlBdVenta")!);
        }

        public void OnGet()
        {
            ClienteDataTable = repo.Select();
        }
    }
}

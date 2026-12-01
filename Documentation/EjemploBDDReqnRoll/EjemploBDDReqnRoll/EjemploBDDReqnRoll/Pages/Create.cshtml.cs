using EjemploBDDReqnRoll.Models;
using EjemploBDDReqnRoll.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjemploBDDReqnRoll.Pages
{
    public class CreateModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private readonly ClienteRepository repo;
        [BindProperty]
        public string CiNit { get; set; }
        [BindProperty]
        public string RazonSocial { get; set; }

        public CreateModel(IConfiguration configuration)
        {
            _configuration = configuration;
            repo = new ClienteRepository(configuration.GetConnectionString("MySqlBdVenta")!);
        }
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();


            Cliente clienteInsert = new Cliente
            {
                CiNit = this.CiNit,
                RazonSocial = this.RazonSocial
            }
            ;

            repo.Insert(clienteInsert);

            return RedirectToPage("Index");
        }
    }
}

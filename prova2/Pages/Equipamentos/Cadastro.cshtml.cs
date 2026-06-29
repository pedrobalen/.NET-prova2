using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using prova2.Models;

namespace prova2.Pages.Equipamentos
{
    public class CadastroModel : PageModel
    {
        private readonly EquipamentoService _service;

        public CadastroModel(EquipamentoService service)
        {
            _service = service;
        }

        [BindProperty]
        public Equipamento Equipamento { get; set; } = new Equipamento();

        public string ErroCodigo { get; set; } = "";

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            if (_service.CodigoExiste(Equipamento.Codigo))
            {
                ErroCodigo = "Já existe um equipamento com este código.";
                return Page();
            }

            _service.Adicionar(Equipamento);
            TempData["Mensagem"] = "Equipamento cadastrado com sucesso!";
            return RedirectToPage("Index");
        }
    }
}

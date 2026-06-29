using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using prova2.Models;

namespace prova2.Pages.Equipamentos
{
    public class ExcluirModel : PageModel
    {
        private readonly EquipamentoService _service;

        public ExcluirModel(EquipamentoService service)
        {
            _service = service;
        }

        [BindProperty]
        public Equipamento Equipamento { get; set; }

        public void OnGet(int codigo)
        {
            Equipamento = _service.BuscarPorCodigo(codigo);
        }

        public IActionResult OnPost()
        {
            if (Equipamento != null)
            {
                _service.Excluir(Equipamento.Codigo);
                TempData["Mensagem"] = "Equipamento excluído com sucesso!";
            }
            return RedirectToPage("Index");
        }
    }
}

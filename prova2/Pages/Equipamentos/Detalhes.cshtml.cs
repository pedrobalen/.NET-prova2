using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using prova2.Models;

namespace prova2.Pages.Equipamentos
{
    public class DetalhesModel : PageModel
    {
        private readonly EquipamentoService _service;

        public DetalhesModel(EquipamentoService service)
        {
            _service = service;
        }

        public Equipamento Equipamento { get; set; }

        public void OnGet(int codigo)
        {
            Equipamento = _service.BuscarPorCodigo(codigo);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using prova2.Models;

namespace prova2.Pages.Equipamentos
{
    public class IndexModel : PageModel
    {
        private readonly EquipamentoService _service;

        public IndexModel(EquipamentoService service)
        {
            _service = service;
        }

        public List<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();

        [BindProperty(SupportsGet = true)]
        public string Busca { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string FiltroSituacao { get; set; } = "";

        public void OnGet()
        {
            List<Equipamento> todos = _service.LerTodos();
            var filtrados = new List<Equipamento>();

            foreach (var eq in todos)
            {
                bool adicionar = true;

                if (!string.IsNullOrWhiteSpace(Busca))
                {
                    if (!eq.Nome.ToLower().Contains(Busca.ToLower()))
                        adicionar = false;
                }

                if (!string.IsNullOrWhiteSpace(FiltroSituacao))
                {
                    if (eq.Situacao.ToString() != FiltroSituacao)
                        adicionar = false;
                }

                if (adicionar)
                    filtrados.Add(eq);
            }

            // ordenar por nome
            filtrados.Sort((a, b) => string.Compare(a.Nome, b.Nome));

            Equipamentos = filtrados;
        }
    }
}

namespace prova2.Models
{
    public class EquipamentoService
    {
        private string caminhoArquivo;

        public EquipamentoService(IWebHostEnvironment env)
        {
            caminhoArquivo = Path.Combine(env.ContentRootPath, "equipamentos.txt");
        }

        public List<Equipamento> LerTodos()
        {
            var lista = new List<Equipamento>();

            if (!File.Exists(caminhoArquivo))
                return lista;

            string[] linhas = File.ReadAllLines(caminhoArquivo);

            foreach (string linha in linhas)
            {
                if (string.IsNullOrWhiteSpace(linha))
                    continue;

                string[] dados = linha.Split(';');

                if (dados.Length < 5)
                    continue;

                var eq = new Equipamento();
                eq.Codigo = int.Parse(dados[0]);
                eq.Nome = dados[1];
                eq.Patrimonio = dados[2];
                eq.Email = dados[3];
                eq.Situacao = Enum.Parse<SituacaoEquipamento>(dados[4]);

                lista.Add(eq);
            }

            return lista;
        }

        public Equipamento BuscarPorCodigo(int codigo)
        {
            List<Equipamento> todos = LerTodos();

            foreach (var eq in todos)
            {
                if (eq.Codigo == codigo)
                    return eq;
            }

            return null;
        }

        public bool CodigoExiste(int codigo)
        {
            List<Equipamento> todos = LerTodos();

            foreach (var eq in todos)
            {
                if (eq.Codigo == codigo)
                    return true;
            }

            return false;
        }

        public void Adicionar(Equipamento eq)
        {
            string linha = eq.Codigo + ";" + eq.Nome + ";" + eq.Patrimonio + ";" + eq.Email + ";" + eq.Situacao;
            File.AppendAllText(caminhoArquivo, linha + Environment.NewLine);
        }

        public void Excluir(int codigo)
        {
            List<Equipamento> todos = LerTodos();
            var novaLista = new List<Equipamento>();

            foreach (var eq in todos)
            {
                if (eq.Codigo != codigo)
                    novaLista.Add(eq);
            }

            var linhas = new List<string>();
            foreach (var eq in novaLista)
            {
                string linha = eq.Codigo + ";" + eq.Nome + ";" + eq.Patrimonio + ";" + eq.Email + ";" + eq.Situacao;
                linhas.Add(linha);
            }

            File.WriteAllLines(caminhoArquivo, linhas);
        }
    }
}

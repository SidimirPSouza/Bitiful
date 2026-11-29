using System.Text.RegularExpressions;

internal static class Utils
{
    internal static string? ValidarCaminhoArquivo(string arquivo)
    {
        try
        {
            var caminho = Environment.GetEnvironmentVariable("USERPROFILE") + $@"\Bitiful\";
            if (!Directory.Exists(caminho))
                Directory.CreateDirectory(caminho);

            var caminhoArquivo = caminho + arquivo;
            if (string.IsNullOrWhiteSpace(caminhoArquivo))
            {
                Console.WriteLine("O caminho do arquivo não deve estar vazio");
                return null;
            }
            else
            {
                if (!File.Exists(caminhoArquivo))
                {
                    using (File.Create(caminhoArquivo))
                    {

                    }

                }
            }
            return caminhoArquivo;
        }catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
    }

    internal static bool ValidarCPF(string cpf)
    {
        var cpfFormatado = Regex.Replace(cpf, "[^0-9]", "");

        if (cpfFormatado.Count() == 11)
        {
            var soma = 0;
            int mult = 10;
            for (int i = 0; i < 9; i++, mult--)
            {
                int num = cpfFormatado[i] - '0';
                soma = soma + (num * mult);
            }
            soma = (soma * 10) % 11;
            soma = soma == 10 ? 0 : soma;

            if (cpfFormatado[9] == soma.ToString()[0])
            {
                soma = 0;
                mult = 11;
                for (int i = 0; i < 10; i++, mult--)
                {
                    int num = cpfFormatado[i] - '0';
                    soma = soma + (num * mult);
                }
                soma = (soma * 10) % 11;
                soma = soma == 10 ? 0 : soma;
                if (cpfFormatado[10] == soma.ToString()[0])
                    return true;
            }
        }
        return false;
    }

    internal static bool ValidaCPFCadastrado(List<Cliente> clientes, string cpf)
    {

        Cliente? cliente = clientes.Find(c => c.Cpf == cpf);

        if (cliente is null) // se o cliente for nulo
        {
            return false; //retorna false se o cliente não está cadastrado
        }
        else
            return true; //retorna true se ele já está cadastrado 
    }

    public static bool ValidaCNPJCadastrado(string cnpj, List<Fornecedor> fornecedores)
    {
        Fornecedor? fornecedor = fornecedores.Find(f => f.Cnpj == cnpj);
        if (fornecedor is null)
        {
            return true;
        }
        else
            return false;
    }

    internal static bool ValidarCNPJ(string cnpj)
    {
        //cnpj = Regex.Replace(cnpj, "[^a-zA-Z]", "");
        cnpj = Regex.Replace(cnpj, "[^0-9]", "");

        if (cnpj.Length == 14)
        {
            List<int> pesos = new List<int> { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int soma = 0;

            for (int i = 0; i < pesos.Count; i++)
            {
                int num = cnpj[i] - '0';
                soma = soma + (num * pesos[i]);
            }
            soma = soma % 11;
            soma = soma < 2 ? 0 : 11 - soma;
            if (cnpj[12] == soma.ToString()[0])
            {
                var newPesos = pesos.Prepend(6).ToList();
                soma = 0;
                for (int i = 0; i < newPesos.Count; i++)
                {
                    int num = cnpj[i] - '0';
                    soma = soma + (num * newPesos[i]);
                }
                soma = soma % 11;
                soma = soma < 2 ? 0 : 11 - soma;
                if (cnpj[13] == soma.ToString()[0])
                    return true;
            }
        }
        return false;
    }

    public static void AlterarSituacao(Cliente cliente)
    {

        if (cliente.Situacao == ESituacao.Ativo)
        {
            cliente.Situacao = ESituacao.Inativo;
        }
        else if (cliente.Situacao == ESituacao.Inativo)
        {
            cliente.Situacao = ESituacao.Ativo;
        }
    }

    //internal static bool ValidarData(string cpf)

    internal static char CriarMenu(List<string> opcoes)
    {
        foreach (string item in opcoes)
            Console.Write(item + "\n") ;
        try
        {
            Console.Write("Informe a opção desejada: ");
            return char.TryParse(Console.ReadLine(), out char option) ? option : '\0';
        }
        catch
        {
            return '\0';
        }
    }

    internal static void mostrarInformacoes<T>(List<T> modelos)
    {
        if (modelos.Count.Equals(0))
        {
            Console.WriteLine("Nenhum contato encontrado!");
            Console.ReadKey();
            return;
        }

        int index = 0;
        bool showing = true;

        while (showing)
        {
            var options = new List<string> { "1 - Primeiro ", "2 - Anterior ", "3 - Próximo ", "4 - Último ", "0 - Sair\n" };

            Console.Clear();
            Console.WriteLine($"Item {index + 1} de {modelos.Count}");
            Console.WriteLine(modelos[index].ToString() + "\n");

            switch (Utils.CriarMenu(options))
            {
                case '1':
                    index = 0;
                    break;

                case '2':
                    if (index > 0) index--;
                    break;

                case '3':
                    if (index < modelos.Count - 1) index++;
                    break;

                case '4':
                    index = modelos.Count - 1;
                    break;

                case '0':
                    showing = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
    //internal ProcurarNaLista

    internal static string FormatarCPFCNPJ(string chave)
    {
       
        return chave = chave.Replace(".", "").Replace("-", "").Replace("/", "");
        
        
    }
}


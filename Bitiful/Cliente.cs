using System.Security.Cryptography;

public class Cliente
{
    public string Cpf { get; private set; }
    public string Nome { get; private set; }
    public DateOnly DataNascimento { get; private set; }
    public DateOnly UltimaCompra { get; private set; }
    public DateOnly DataCadastro { get; private set; }
    public char Sexo { get; private set; }
    public ESituacao Situacao { get; set; }

    public Cliente(string cpf, string nome, DateOnly dataNascimento, char sexo, ESituacao situacao)
    {
        this.Cpf = cpf;
        this.Nome = nome;
        this.DataNascimento = dataNascimento;
        this.UltimaCompra = DateOnly.FromDateTime(DateTime.Today);
        this.DataCadastro = DateOnly.FromDateTime(DateTime.Today);
        this.Sexo = char.ToUpper(sexo);
        this.Situacao = situacao;
    }

    public Cliente(string cpf)
    {
        this.Cpf = cpf;
    }

    //VALIDAÇÕES

    public static bool ValidaLetrasNome(string nome)
    {
        if (string.IsNullOrEmpty(nome))
        {
            return false;
        }

        for (int i = 0; i < nome.Length; i++)

        {
            if (!char.IsLetter(nome[i]) && nome[i] != ' ')

            {
                return false;
            }
        }
        return true;
    } // irá validar se o nome possui apenas letras e espaço 
    public static bool ValidaTamanhoNome(string nome)
    {
        if (nome.Length > 50)
        {
            return false;
        }
        return true;
    } // irá validar se o tamanho do nome é menor ou igual a 50 se for retona true
    public static bool ValidaNome(string nome)
    {
        if (!ValidaLetrasNome(nome))
        {
            return false;
        }

        if (!ValidaTamanhoNome(nome))
        {
            return false;
        }
        return true;
    }// verifica se os metodos ValidaTamanhoNome e ValidaLetrasNome retornam true, caso sim ele irá retonar true se não retorna false (acredito ser o ideal criar essa função pois depois chamamos apenas ela ao invés de ter que chamar as duas acima)
    public bool ValidaMaioridade(DateOnly dataNascimento) // Valida se é maior de idade
    {
        DateOnly dataPresente = DateOnly.FromDateTime(DateTime.Today);

        DateOnly dataMaioridade = dataNascimento.AddYears(18);

        if (dataPresente >= dataMaioridade)
        {
            return true;
        }

        return false;
    }
    public static bool ValidaDataNascimento(DateOnly dataNascimento)
    {
        if (dataNascimento > DateOnly.FromDateTime(DateTime.Today))
        {
            return false;
        }
        else
            return true;
    }
    public static bool ValidaSexo(char sexo)
    {
        if (sexo == 'M' || sexo == 'F')
        {
            return true;
        }
        return false;

    }// verifica se sexo recebeu M ou F e retorna true caso sim, senão retorna false



    //ALTERAÇÃO DE DADOS
    public void AlterarNome(string nome)
    {
        if (ValidaNome(nome))
        {
            this.Nome = nome;
            Console.WriteLine($"Nome foi alterado com sucesso para {nome}");
        }
        else
        {
            Console.WriteLine("Não foi possivel realizar a alteração do NOME");
        }

    } // Recebe o novo nome e chama função validar nome, se retonar true ele atribui o novo nome para a propriedade Nome
    public void AlterarDataNascimento(DateOnly dataNascimento)
    {
        if (ValidaDataNascimento(dataNascimento))
        {
            this.DataNascimento = dataNascimento;
            Console.WriteLine($"Nome data de nascimento foi alterada com sucesso para {dataNascimento}");
        }
        else
        {
            Console.WriteLine("Não foi possivel realizar a alteração da DATA DE NASCIMENTO. ");
        }
    }
    public void AlterarSexo(char sexo)
    {
        if (ValidaSexo(sexo))
        {
            this.Sexo = char.ToUpper(sexo);
            Console.WriteLine($"Sexo foi alterado com sucesso para:{sexo}");
        }
        else
        {
            Console.WriteLine("Não foi possivel realizar a alteração do SEXO. ");
        }

    }

    //ADIÇÃO E REMOÇÃO 
    public static bool AdicionaInadimplentes(List<Cliente> clientes, List<Cliente> inadimplentes, string cpf)
    {
        try
        {
            if (inadimplentes.Find(c => c.Cpf == cpf) is null) //receba um cliente c e retorne se o CPF dele é igual ao CPF procurado, se for nulo é porque ele não está na lista de inadimplentes.
            {

                Cliente? cliente = clientes.Find(c => c.Cpf == cpf); // cria um objeto do tipo cliente e irá receber os dados do objeto com o cpf

                if (cliente is not null) // se existir na lista de cliente ele adiciona na lista de inadimplentes 
                {
                    Cliente inadimplente = new Cliente(cliente.Cpf);
                    inadimplentes.Add(inadimplente);
                    return true;
                }
                else
                {
                    Console.WriteLine("Cadastro de cliente não encontrado!");
                    return false;
                }

            }
            else
            {
                Console.WriteLine("O cliente já está na lista de inadimplente");
                return false;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Erro ao adicionar cliente inadimplente: {e.Message}");
        }
        return false;

    } // Adiciona um CPF na lista de inadimplente
    public static List<Cliente> AdicionaClientes(List<Cliente> clientes)
    {

        string? cpf = null;
        string? nome = null;
        DateOnly dataNascimento;
        DateOnly dataCadastro = DateOnly.FromDateTime(DateTime.Today);
        DateOnly ultimaCompra = DateOnly.FromDateTime(DateTime.Today);
        char sexo = ' ';
        char status;
        bool situacaoValida = false;
        bool dataValida = false;
        ESituacao situacao;



        while (string.IsNullOrEmpty(cpf))
        {
            Console.WriteLine("Digite seu CPF:");
            cpf = Console.ReadLine();
            cpf = Utils.FormatarCPFCNPJ(cpf);

            if (!Utils.ValidarCPF(cpf))
            {
                Console.WriteLine("CPF digitado está incorreto.");
                cpf = null;
            }
            else if (Utils.ValidaCPFCadastrado(clientes, cpf))
            {
                Console.WriteLine("CPF já cadastrado no sistema.");
                cpf = null;
            }
        }

        while (string.IsNullOrEmpty(nome))
        {
            Console.WriteLine("Digite seu nome:");
            nome = Console.ReadLine();

            if (!ValidaNome(nome))
            {
                Console.WriteLine("O nome digitado é inválido ou supera o limite de 50 caracteres.");
                nome = null;
            }
        }

        do
        {
            Console.WriteLine("Digite sua data de nascimento (DD/MM/AAAA):");
            dataValida = DateOnly.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", out dataNascimento);
            if (!dataValida || !ValidaDataNascimento(dataNascimento))
            {
                Console.WriteLine("Data de nascimento inválida.");
                dataValida = false;
            }


        } while (dataValida == false);

        while (sexo == ' ')
        {
            Console.WriteLine("Digite seu sexo (M -Masculino/F -Feminino)");
            char.TryParse(Console.ReadLine(), out sexo);
            sexo = char.ToUpper(sexo);

            if (!ValidaSexo(sexo))
            {
                Console.WriteLine("Sexo digitado está incorreto");
                sexo = ' ';
            }
        }

        do
        {
            Console.WriteLine("Digite a situação (A - Ativo | I - Inativo):");

            char.TryParse(Console.ReadLine(), out status);

            status = char.ToUpper(status);

            situacao = (ESituacao)status; // Converte o char para o tipo ESituacao

            situacaoValida = Enum.IsDefined(typeof(ESituacao), situacao); //Verifica se o valor existe dentro do enum ESituacao

            if (!situacaoValida)
            {
                Console.WriteLine("Valor digitado é inválido");
            }

        } while (!situacaoValida);


        var novoCliente = new Cliente(cpf, nome, dataNascimento, sexo, situacao);
        clientes.Add(novoCliente);
        return clientes;
    }// Adiciona cliente na lista de clientes
    public static bool RemoveCliente(List<Cliente> clientes, string cpf) // Remove serve tanto para clientes normais quanto inadimplente basta apenas trocar o parametro da lista
    {
        try
        {
            Cliente? cliente = clientes.Find(c => c.Cpf == cpf); //receba um cliente c e retorne se o CPF dele é igual ao CPF procurado.

            if (cliente is not null) // se o cliente não for nulo (ou seja se encontrar o cliente)
            {
                return clientes.Remove(cliente); //remove o cliente da lista de inadimplentes
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Erro ao remover cliente inadimplente: {e.Message}");
        }
        return false;
    }

    // BUSCA
    public static Cliente? BuscaCliente(List<Cliente> clientes, string cpf) // Serve tanto para clientes normais quanto inadimplente basta apenas trocar o parametro da lista
    {
        Cliente? cliente = clientes.Find(c => c.Cpf == cpf); // cria um objeto do tipo cliente e irá receber os dados do objeto com o cpf  

        if (cliente is not null) //recebe um cliente e se o CPF dele não for nulo retorna o cliente 
        {
            return cliente;
        }
        else
        {
            Console.WriteLine("Cliente não encontrado");
            return null;
        }
    }
    public static void ListaInadimplente(List<Cliente> clientes, List<Cliente> inadimplentes, string cpf)
    {
        try
        {
            if (inadimplentes.Find(c => c.Cpf == cpf) is not null) //receba um cliente c e retorne se o CPF dele é igual ao CPF procurado, se for nulo é porque ele não está na lista de inadimplentes.
            {
                Cliente? cliente = clientes.Find(c => c.Cpf == cpf); // cria um objeto do tipo cliente e irá receber os dados do objeto com o cpf if (cliente is not null) // se existir na lista de cliente ele adiciona na lista de inadimplentes
                {
                    ExibirCliente(cliente);
                }
            }
            else
            {
                Console.WriteLine("Cliente não encontrado na lista de inadimplentes");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Erro ao adicionar cliente inadimplente: {e.Message}");
        }

    }
    public static void ExibirCliente(Cliente cliente)
    {
        Console.WriteLine("======================================");
        Console.WriteLine($"CPF: {cliente.Cpf}");
        Console.WriteLine($"Nome: {cliente.Nome}");
        Console.WriteLine($"Nascimento: {cliente.DataNascimento:dd/MM/yyyy}");
        Console.WriteLine($"Última compra: {cliente.UltimaCompra:dd/MM/yyyy}");
        Console.WriteLine($"Cadastro: {cliente.DataCadastro:dd/MM/yyyy}");
        Console.WriteLine($"Sexo: {cliente.Sexo}");
        Console.WriteLine($"Situação: {cliente.Situacao}");
        Console.WriteLine("======================================");
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    } // Necessario passar o parametro de cliente que deseja exibir

    // LISTAS
    public static List<Cliente> CarregaClientes(string arquivo)
    {
        var clientes = new List<Cliente>();
        var diretorio = Utils.ValidarCaminhoArquivo(arquivo);

        try
        {
            {
                foreach (var cliente in File.ReadAllLines(diretorio))
                {
                    if (cliente.Length > 100)
                    {
                        Console.WriteLine("Registro inválido.");
                        continue;
                    }

                    string cpf = cliente.Substring(0, 11).Trim();

                    string nome = cliente.Substring(11, 50).Trim();

                    DateOnly dataNascimento = DateOnly.ParseExact(cliente.Substring(61, 10), "dd/MM/yyyy");

                    DateOnly ultimaCompra = DateOnly.ParseExact(cliente.Substring(71, 10), "dd/MM/yyyy");

                    DateOnly dataCadastro = DateOnly.ParseExact(cliente.Substring(81, 10), "dd/MM/yyyy");

                    string sexo = cliente.Substring(91, 1);
                    char caractereSexo = char.Parse(sexo);


                    string status = cliente.Substring(92, 1);
                    char caractereSitaucao = char.Parse(status);
                    ESituacao situacao = (ESituacao)caractereSitaucao;


                    var novoCliente = new Cliente(cpf, nome, dataNascimento, caractereSexo, situacao);

                    clientes.Add(novoCliente);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ocorreu um erro ao carregar os clientes: {e.Message}");
        }

        return clientes;
    }
    public static List<Cliente> CarregaInadimplentes(string arquivo)
    {
        var clientes = new List<Cliente>();
        var diretorio = Utils.ValidarCaminhoArquivo(arquivo);

        try
        {
            foreach (var cliente in File.ReadAllLines(diretorio))
            {
                if (cliente.Length > 11)
                {
                    Console.WriteLine("Registro inválido.");
                    continue;
                }

                string cpf = cliente.Substring(0, 11).Trim();

                var novoCliente = new Cliente(cpf);

                clientes.Add(novoCliente);
            }

        }
        catch (Exception e)
        {
            Console.WriteLine($"Ocorreu um erro ao carregar os clientes: {e.Message}");
        }

        return clientes;
    }

    //SALVAR LISTA
    public static void SalvarListas(List<Cliente> clientes, string arquivo) // Serve para qualquer lista basta trocar a lista no parametro
    {
        try
        {
            var diretorio = Utils.ValidarCaminhoArquivo(arquivo);

            using (var sw = new StreamWriter(diretorio))
            {
                foreach (var cliente in clientes)
                {
                    sw.WriteLine(cliente.ToFile());
                }
            }
            Console.WriteLine("Arquivo foi salvo com sucesso");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ocorreu um erro ao salvar os contatos: {e.Message}");
        }
    }
    public static void SalvarListasInadimplente(List<Cliente> inadimplente, string arquivo) // Serve para qualquer lista basta trocar a lista no parametro
    {
        try
        {
            var diretorio = Utils.ValidarCaminhoArquivo(arquivo);

            using (var sw = new StreamWriter(diretorio))
            {
                foreach (var cliente in inadimplente)
                {
                    string cpf = cliente.Cpf;
                    sw.WriteLine(cliente.ToFile(cpf));
                }
            }
            Console.WriteLine("Arquivo foi salvo com sucesso");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ocorreu um erro ao salvar os contatos: {e.Message}");
        }
    }

    //FORMATAÇÃO PARA ARQUIVO
    public string ToFile()
    {

        return $"{Cpf.PadRight(11, ' ')}" +
            $"{Nome.PadRight(50, ' ')}" +
            $"{DataNascimento.ToString("dd/MM/yyyy")}" +
            $"{UltimaCompra.ToString("dd/MM/yyyy")}" +
            $"{DataCadastro.ToString("dd/MM/yyyy")}" +
            $"{Sexo}" +
            $"{Situacao}";
    }

    public string ToFile(string cpf)
    {
        return $"{Cpf.PadRight(11, ' ')}";
    }

    public override string ToString()
    {

        return $"""
                    {Cpf}
                    {Nome} 
                    {DataNascimento.ToString("dd/MM/yyyy")}
                    {UltimaCompra.ToString("dd/MM/yyyy")}
                    {DataCadastro.ToString("dd/MM/yyyy")}
                    {Sexo} 
                    {Situacao}
                    """;

    }
}

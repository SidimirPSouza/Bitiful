using Biltiful.ConsoleApp.Models;
using Biltiful.ConsoleApp.Repositories;
using Biltiful.ConsoleApp.Services;
using Microsoft.VisualBasic;
using System.Globalization;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions;


public class Menus
{
    #region comentado
    //public static void Iniciar()
    //{
    //    var menu = new List<string>()
    //    {
    //        "1 - Clientes",
    //        "2 - Fornecedores",
    //        "3 - Materia Prima",
    //        "4 - Produção",
    //        "5 - Produtos",
    //        "6 - Compras",
    //        "7 - Vendas",
    //        "0 - Encerrar"
    //    };

    //    while (true)
    //    {
    //        cabecalhoMenuPrincipal();
    //        switch (Utils.CriarMenu(menu))
    //        {
    //            case '1':
    //                IniciarClientes();
    //                break;

    //            case '2':
    //                IniciarFornecedor();
    //                break;

    //            case '3':
    //                IniciarMateriaPrima();
    //                break;

    //            case '4':
    //                MenuProducao();
    //                break;
    //            case '5':
    //                IniciarProduto();
    //                break;


    //            case '7':
    //                MenuVenda();
    //                break;

    //            case '0':
    //                Console.WriteLine("Opção inválida!");
    //                break;

    //            default:
    //                Console.WriteLine("Opção inválida!");
    //                break;
    //        }
    //    }
    //}
    #endregion
    public static void IniciarModuloAdmin(Usuario usuario)
    {
        var menuPrincipal = new MenuPrincipal(new AutorizacaoService());
        var menu = new List<string>()
        {
            "1 - Clientes",
            "2 - Fornecedores",
            "3 - Materia Prima",
            "4 - Produção",
            "5 - Produtos",
            "6 - Compras",
            "7 - Vendas",
            "0 - Encerrar"
        };
        while (true)
        {
            cabecalhoMenuPrincipal();
            switch (Utils.CriarMenu(menu))
            {
                case '1':
                    IniciarClientes();
                    break;

                case '2':
                    IniciarFornecedor();
                    break;

                case '3':
                    IniciarMateriaPrima();
                    break;

                case '4':
                    MenuProducao();
                    break;
                case '5':
                    IniciarProduto();
                    break;

                case '6':
                    Compra.ExecutarMenu();
                    break;

                case '7':
                    MenuVenda();
                    break;

                case '0':
                    return;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }

    public static void IniciarModuloProducao(Usuario usuario)
    {
        var menuPrincipal = new MenuPrincipal(new AutorizacaoService());
        var menu = new List<string>()
        {
            "1 - Produção",
            "2 - Produtos",
            "0 - Encerrar"
        };
        while (true)
        {
            cabecalhoMenuPrincipal();
            switch (Utils.CriarMenu(menu))
            {
                case '1':
                    MenuProducao();
                    break;

                case '2':
                    IniciarProduto();
                    break;

                case '0':
                    return;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }

    public static void IniciarModuloVendas(Usuario usuario)
    {
        var menuPrincipal = new MenuPrincipal(new AutorizacaoService());
        var menu = new List<string>()
        {
            "1 - Clientes",
            "2 - Vendas",
            "0 - Encerrar"
        };
        while (true)
        {
            cabecalhoMenuPrincipal();
            switch (Utils.CriarMenu(menu))
            {
                case '1':
                    IniciarClientes();
                    break;

                case '2':
                    MenuVenda();
                    break;

                case '0':
                    return;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }

    public static void IniciarModuloCompras(Usuario usuario)
    {
        var menuPrincipal = new MenuPrincipal(new AutorizacaoService());
        var menu = new List<string>()
        {
            "1 - Fornecedores",
            "2 - Materia Prima",
            "3 - Compras",
            "0 - Encerrar"
        };
        while (true)
        {
            cabecalhoMenuPrincipal();
            switch (Utils.CriarMenu(menu))
            {
                case '1':
                    IniciarFornecedor();
                    break;

                case '2':
                    IniciarMateriaPrima();
                    break;

                case '3':
                    Compra.ExecutarMenu();
                    break;

                case '0':
                    return;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }


    #region Clientes
    public static void IniciarClientes()
    {
        var menuClientes = new List<string>()
    {
        "1 - Cadastrar Cliente",
        "2 - Buscar Cliente",
        "3 - Listar Clientes",
        "4 - Editar Cliente",
        "5 - Ativar/Inativar Cliente",
        "6 - Clientes Inadimplentes",
        "0 - Voltar",
    };

        var arquivo = "Clientes.dat";
        var cpf = string.Empty;
        var clientes = Cliente.CarregaClientes(arquivo);
        Cliente? cliente = null;
        Console.Clear();
        switch (Utils.CriarMenu(menuClientes))
        {
            case '1':
                Console.Clear();
                Cliente.AdicionaClientes(clientes);
                Cliente.SalvarListas(clientes, arquivo);
                break;

            case '2':
                while (string.IsNullOrEmpty(cpf))
                {
                    Console.Clear();
                    Console.WriteLine("Se deseja sair digite 0");
                    Console.WriteLine("Digite o CPF do cliente que deseja buscar:");
                    cpf = Utils.FormatarCPFCNPJ(Console.ReadLine());

                    if (cpf == "0")
                    {
                        IniciarClientes();
                        return;
                    }
                    else if (!Utils.ValidaCPFCadastrado(clientes, cpf) || !Utils.ValidarCPF(cpf))
                    {
                        cpf = string.Empty;
                        Console.WriteLine("CPF inválido ou não cadastrado!");
                    }

                }
                cliente = clientes.Find(c => c.Cpf == cpf);
                Cliente.ExibirCliente(Cliente.BuscaCliente(clientes, cpf));
                IniciarClientes();
                break;

            case '3':
                Console.Clear();
                Utils.mostrarInformacoes(clientes);
                IniciarClientes();
                break;

            case '4':
                AlterarCliente(clientes, arquivo, null);
                break;

            case '5':
                while (string.IsNullOrEmpty(cpf))
                {
                    Console.Clear();
                    Console.WriteLine("Se deseja sair digite 0");
                    Console.WriteLine("Digite o CPF do cliente que deseja alterar a situação:");
                    cpf = Utils.FormatarCPFCNPJ(Console.ReadLine());
                    if (cpf == "0")
                    {
                        IniciarClientes();
                    }
                    else if (!Utils.ValidaCPFCadastrado(clientes, cpf) && Utils.ValidarCPF(cpf))
                    {
                        cpf = string.Empty;
                        Console.WriteLine("CPF inválido ou não cadastrado!");
                    }

                }
                cliente = clientes.Find(c => c.Cpf == cpf);
                Utils.AlterarSituacao(cliente);
                Cliente.SalvarListas(clientes, arquivo);
                Console.WriteLine("Situação foi alterado com sucesso!");
                break;

            case '6':
                Console.Clear();
                var arquivoInadimplente = "Risco.dat";
                var inadimplentes = Cliente.CarregaInadimplentes(arquivoInadimplente);
                Inadimplente(clientes, inadimplentes, arquivoInadimplente);
                break;

            case '0':
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }

    }

    public static void Inadimplente(List<Cliente> clientes, List<Cliente> inadimplentes, string arquivo)
    {
        var cpf = string.Empty;
        var menuClienteInadimplente = new List<string>()
{
    "1 - Inserir Cliente na lista de Inadimplencia",
    "2 - remover Cliente na lista de Inadimplencia",
    "3 - Buscar Cliente Inadimplente",
    "4 - Listar Clientes Inadimplentes",
    "0 - Voltar",
};
        switch (Utils.CriarMenu(menuClienteInadimplente))
        {
            case '1':
                while (string.IsNullOrEmpty(cpf))
                {
                    Console.Clear();
                    Console.WriteLine("Se deseja sair digite 0");
                    Console.WriteLine("Digite o CPF do cliente que deseja buscar:");
                    cpf = Utils.FormatarCPFCNPJ(Console.ReadLine());

                    if (cpf == "0")
                    {
                        Console.Clear();
                        Inadimplente(clientes, inadimplentes, arquivo);

                    }
                    else if (!Utils.ValidaCPFCadastrado(clientes, cpf) && Utils.ValidarCPF(cpf))
                    {
                        cpf = string.Empty;
                        Console.WriteLine("CPF inválido ou não cadastrado!");
                    }

                }
                Cliente.AdicionaInadimplentes(clientes, inadimplentes, cpf);
                Console.WriteLine("Cliente inadimplente adicionado com sucesso!");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                Cliente.SalvarListasInadimplente(inadimplentes, arquivo);
                Inadimplente(clientes, inadimplentes, arquivo);

                break;

            case '2':
                while (string.IsNullOrEmpty(cpf))
                {
                    Console.Clear();
                    Console.WriteLine("Se deseja sair digite 0");
                    Console.WriteLine("Digite o CPF do cliente que deseja Remover:");
                    cpf = Utils.FormatarCPFCNPJ(Console.ReadLine());

                    if (cpf == "0")
                    {
                        Console.Clear();
                        Inadimplente(clientes, inadimplentes, arquivo);
                    }
                    else if (!Utils.ValidaCPFCadastrado(clientes, cpf) && Utils.ValidarCPF(cpf))
                    {
                        cpf = string.Empty;
                        Console.WriteLine("CPF inválido ou não cadastrado!");
                    }

                }

                Cliente.RemoveCliente(inadimplentes, cpf);
                Console.WriteLine("Cliente inadimplente removido com sucesso!");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                Cliente.SalvarListas(inadimplentes, arquivo);
                Inadimplente(clientes, inadimplentes, arquivo);

                break;

            case '3':
                while (string.IsNullOrEmpty(cpf))
                {
                    Console.Clear();
                    Console.WriteLine("Se deseja sair digite 0");
                    Console.WriteLine("Digite o CPF do cliente que deseja buscar:");
                    cpf = Utils.FormatarCPFCNPJ(Console.ReadLine());

                    if (cpf == "0")
                    {
                        Console.Clear();
                        Inadimplente(clientes, inadimplentes, arquivo);
                    }
                    else if (!Utils.ValidaCPFCadastrado(clientes, cpf) && Utils.ValidarCPF(cpf))
                    {
                        cpf = string.Empty;
                        Console.WriteLine("CPF inválido ou não cadastrado!");
                    }


                }
                Cliente.ListaInadimplente(clientes, inadimplentes, cpf);
                Console.Clear();
                Inadimplente(clientes, inadimplentes, arquivo);

                break;

            case '4':
                var listagem = new List<Cliente>();
                foreach (var inadimplente in inadimplentes)
                {
                    var cliente = clientes.Find(c => c.Cpf == inadimplente.Cpf);
                    listagem.Add(cliente);
                }
                Utils.mostrarInformacoes(listagem);
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                Inadimplente(clientes, inadimplentes, arquivo);
                break;

            case '0':
                IniciarClientes();
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }

    public static void AlterarCliente(List<Cliente> clientes, string arquivo, string? cpf)
    {
        Console.Clear();
        bool salvo = false;
        var confirmacaoValor = '\0';

        var menuAlteraClientes = new List<string>()
    {
        "1 - Alterar nome",
        "2 - Alterar data de nascimento",
        "3 - Alterar Sexo",
        "4 - Salvar",
        "5 - Mudar cliente a ser alterado",
        "0 - Voltar"
    };

        if (cpf == null)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Digite 0 para cancelar");
                Console.WriteLine("Digite o CPF do cliente que deseja alterar");
                cpf = Utils.FormatarCPFCNPJ(Console.ReadLine());

                if (cpf == "0")
                {
                    IniciarClientes();
                    return;
                }

            } while (!Utils.ValidarCPF(cpf) && Utils.ValidaCPFCadastrado(clientes, cpf));
        }
        Cliente? cliente = clientes.Find(c => c.Cpf == cpf);
        switch (Utils.CriarMenu(menuAlteraClientes))
        {
            case '1':
                var nome = string.Empty;
                do
                {
                    Console.Clear();
                    Console.WriteLine("Digite 0 para cancelar");
                    Console.Write("Digite o novo nome:");
                    nome = Console.ReadLine();
                    if (nome == "0")
                    {
                        AlterarCliente(clientes, arquivo, cpf);
                        return;
                    }
                } while (!Cliente.ValidaNome(nome));

                cliente.AlterarNome(nome);
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
                AlterarCliente(clientes, arquivo, cpf);
                break;

            case '2'://FEITO COM AJUDA DO CHATGPT
                DateOnly nasc;
                bool conversao;
                string[] formatos = { "dd/MM/yyyy", "ddMMyyyy" };

                do
                {
                    Console.Clear();
                    Console.WriteLine("Digite 0 para cancelar");
                    Console.Write("Digite a nova data de nascimento (DD/MM/AAAA):");
                    string entrada = Console.ReadLine() ?? string.Empty;
                    if (entrada == "0")
                    {
                        AlterarCliente(clientes, arquivo, cpf);
                        return;
                    }
                    conversao = DateOnly.TryParseExact(entrada, formatos, CultureInfo.InvariantCulture, DateTimeStyles.None, out nasc);
                } while (!conversao || !Cliente.ValidaDataNascimento(nasc));

                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
                cliente.AlterarDataNascimento(nasc);
                AlterarCliente(clientes, arquivo, cpf);
                break;

            case '3':
                var sexo = '\0';
                do
                {
                    Console.Clear();
                    Console.WriteLine("Digite 0 para cancelar");
                    Console.Write("Digite o novo sexo (M/F):");
                    char.TryParse(Console.ReadLine(), out sexo);

                    if (sexo == '0')
                    {
                        AlterarCliente(clientes, arquivo, cpf);
                        return;
                    }
                    sexo = char.ToUpper(sexo);
                } while (!Cliente.ValidaSexo(sexo));
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
                cliente.AlterarSexo(sexo);
                AlterarCliente(clientes, arquivo, cpf);
                break;

            case '4':
                do
                {
                    Console.Clear();
                    Console.WriteLine("Deseja Salvar? (S/N)");
                    char.TryParse(Console.ReadLine(), out confirmacaoValor);
                    confirmacaoValor = char.ToUpper(confirmacaoValor);

                    if (confirmacaoValor == 'S')
                    {
                        Cliente.SalvarListas(clientes, arquivo);
                        salvo = true;
                        Console.WriteLine("Valores salvos com sucesso!");
                        do
                        {
                            Console.WriteLine("Deseja Continuar Editando? (S/N)");
                            char.TryParse(Console.ReadLine(), out confirmacaoValor);
                            confirmacaoValor = char.ToUpper(confirmacaoValor);
                            if (confirmacaoValor == 'S')
                            {
                                AlterarCliente(clientes, arquivo, cpf);
                            }
                            else if (confirmacaoValor == 'N')
                            {
                                IniciarClientes();
                            }
                            else
                            {
                                Console.WriteLine("Digite uma opção válida!");
                                Console.WriteLine("Pressione enter para continuar.");
                                Console.ReadKey();
                            }
                        } while (confirmacaoValor != 'S' && confirmacaoValor != 'N');
                    }
                    else if (confirmacaoValor == 'N')
                    {
                        AlterarCliente(clientes, arquivo, cpf);
                    }
                    else
                    {
                        Console.WriteLine("Digite uma opção válida!");
                        Console.WriteLine("Pressione enter para continuar.");
                        Console.ReadKey();
                    }
                } while (confirmacaoValor != 'S' && confirmacaoValor != 'N');
                break;

            case '5':
                do
                {
                    Console.Clear();
                    Console.WriteLine("Deseja alterar o cliente a ser modificado? (S/N)");
                    char.TryParse(Console.ReadLine(), out confirmacaoValor);
                    confirmacaoValor = char.ToUpper(confirmacaoValor);

                    if (confirmacaoValor == 'S')
                    {
                        AlterarCliente(clientes, arquivo, null);
                    }
                    else if (confirmacaoValor == 'N')
                    {
                        AlterarCliente(clientes, arquivo, cpf);
                    }
                    if (confirmacaoValor != 'N' && confirmacaoValor != 'S')
                    {
                        Console.WriteLine("Digite uma opção válida!");
                    }
                } while (confirmacaoValor != 'S' && confirmacaoValor != 'N');
                break;

            case '0':

                do
                {
                    Console.Clear();
                    if (salvo == false)
                    {
                        Console.WriteLine("Tem certeza que deseja sair sem salvar? (S/N)");
                        char.TryParse(Console.ReadLine(), out confirmacaoValor);
                        confirmacaoValor = char.ToUpper(confirmacaoValor);

                        if (confirmacaoValor == 'N')
                        {
                            Cliente.SalvarListas(clientes, arquivo);
                            salvo = true;
                        }
                        if (confirmacaoValor != 'N' && confirmacaoValor != 'S')
                        {
                            Console.WriteLine("Digite uma opção válida!");
                            Console.WriteLine("Pressione enter para continuar.");
                            Console.ReadKey();
                        }
                    }
                } while (confirmacaoValor != 'S' && confirmacaoValor != 'N');


                IniciarClientes();
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }

    #endregion

    #region Fornecedor
    public static void IniciarFornecedor()
    {
        var menuFornecedores = new List<string>()
    {
        "1 - Cadastrar Fornecedor",
        "2 - Buscar Fornecedor",
        "3 - Listar Fornecedores",
        "4 - Editar Fornecedor",
        "5 - Ativar/Inativar Fornecedor",
        "6 - Fornecedores Bloqueados",
        "0 - Voltar",
    };

        var arquivo = "Fornecedores.dat";
        var caminhoArquivo = Utils.ValidarCaminhoArquivo(arquivo);
        var fornecedores = Fornecedor.CarregarFornecedores(caminhoArquivo);
        Console.Clear();
        switch (Utils.CriarMenu(menuFornecedores))
        {
            case '1':
                Console.Clear();
                fornecedores.Add(Fornecedor.CriarFornecedor(fornecedores));
                Fornecedor.SalvarFornecedores(fornecedores, caminhoArquivo);
                IniciarFornecedor();
                break;

            case '2':
                Console.Clear();
                Console.WriteLine("Digite o CNPJ do fornecedor que deseja buscar");
                var cnpj = Regex.Replace(Console.ReadLine(), @"\D", "");
                Fornecedor? fornecedor = fornecedores.Find(f => f.Cnpj == cnpj);
                Console.WriteLine(fornecedor.ToString());
                Console.ReadKey();
                IniciarFornecedor();
                break;

            case '3':
                Console.Clear();
                Utils.mostrarInformacoes(fornecedores);
                IniciarFornecedor();
                break;

            case '4':
                AlterarFornecedor(fornecedores, caminhoArquivo, null);
                break;

            case '5':
                Console.Clear();
                Console.WriteLine("Digite o CNPJ do fornecedor que deseja alterar");
                cnpj = Regex.Replace(Console.ReadLine(), @"\D", "");
                Fornecedor.AlterarStatusFornecedor(cnpj, fornecedores);
                Fornecedor.SalvarFornecedores(fornecedores, caminhoArquivo);
                Console.WriteLine("Situação foi alterada com sucesso!");
                IniciarFornecedor();
                break;

            case '6':
                Console.Clear();
                var arquivoBloqueados = "Bloqueados.dat";
                arquivoBloqueados = Utils.ValidarCaminhoArquivo(arquivoBloqueados);
                Console.WriteLine("Digite o CNPJ do fornecedor que deseja verificar");
                cnpj = Regex.Replace(Console.ReadLine(), @"\D", "");
                var bloqueados = Fornecedor.CarregarBloqueados(arquivoBloqueados);
                Bloqueados(fornecedores, bloqueados, cnpj, arquivoBloqueados);
                break;

            case '0':
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }

    }

    public static void Bloqueados(List<Fornecedor> fornecedores, List<Fornecedor> bloqueados, string cnpj, string arquivo)
    {
        var menuFornecedorBloqueado = new List<string>()
{
    "1 - Bloquear Fornecedor",
    "2 - Desbloquear Fornecedor",
    "3 - Buscar Fornecedor Bloqueado",
    "4 - Listar Fornecedor Bloqueado",
    "0 - Voltar",
};
        switch (Utils.CriarMenu(menuFornecedorBloqueado))
        {
            case '1':
                if (Fornecedor.BloquearFornecedor(cnpj, fornecedores, arquivo))
                {
                    Console.WriteLine("Fornecedor bloqueado com sucesso!");
                }
                Bloqueados(fornecedores, bloqueados, cnpj, arquivo);
                break;

            case '2':
                if (Fornecedor.DesbloquearFornecedor(cnpj, bloqueados, arquivo))
                {
                    Console.WriteLine("Fornecador desbloqueado com sucesso!");
                }
                Bloqueados(fornecedores, bloqueados, cnpj, arquivo);
                break;

            case '3':
                var fornecedorBloqueado = bloqueados.Find(f => f.Cnpj == cnpj);
                Console.WriteLine(fornecedores.Find(f => f.Cnpj == fornecedorBloqueado.Cnpj).ToString());
                Bloqueados(fornecedores, bloqueados, cnpj, arquivo);
                break;

            case '4':
                var listagem = new List<Fornecedor>();
                foreach (var bloqueado in bloqueados)
                {
                    var fornecedor = fornecedores.Find(f => f.Cnpj == bloqueado.Cnpj);
                    listagem.Add(fornecedor);
                }
                Utils.mostrarInformacoes(listagem);
                Bloqueados(fornecedores, bloqueados, cnpj, arquivo);
                break;

            case '0':
                IniciarFornecedor();
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }

    public static void AlterarFornecedor(List<Fornecedor> fornecedores, string arquivo, string? cnpj)
    {
        Console.Clear();
        bool salvo = false;
        var menuAlteraFornecedor = new List<string>()
    {
        "1 - Alterar razão social",
        "2 - Alterar data de abertura",
        "3 - Salvar",
        "4 - Mudar Fornecedor a ser alterado",
        "0 - Voltar"
    };

        if (cnpj == null)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Digite o CNPJ do Fornecedor que deseja alterar");
                cnpj = Regex.Replace(Console.ReadLine(), @"\D", "");
            } while (!Utils.ValidarCNPJ(cnpj));
            //&& Utils.ValidaCNPJCadastrado(fornedores, cnpj)
        }
        Fornecedor? fornecedor = fornecedores.Find(c => c.Cnpj == cnpj);
        switch (Utils.CriarMenu(menuAlteraFornecedor))
        {
            case '1':
                Console.WriteLine("Digite a nova razão social");
                var razao = Console.ReadLine();
                fornecedor.AlterarRazaoSocial(razao);
                Console.Clear();
                Console.WriteLine("Deseja continuar editando o fornecedor? (S/N)");
                var confirmacao = char.Parse(Console.ReadLine().ToUpper());
                if (confirmacao == 'S')
                    AlterarFornecedor(fornecedores, arquivo, null);
                break;

            case '2':
                Console.WriteLine("Digite a nova data de abertura");
                var abertura = DateOnly.ParseExact(Console.ReadLine(), "dd/MM/yyyy");
                fornecedor.AlterarDataAbertura(abertura);
                Console.WriteLine("Deseja continuar editando o fornecedor? (S/N)");
                confirmacao = char.Parse(Console.ReadLine().ToUpper());
                if (confirmacao == 'S')
                    AlterarFornecedor(fornecedores, arquivo, cnpj);
                break;

            case '3':
                Console.WriteLine("Deseja Salvar? (S/N)");
                confirmacao = char.Parse(Console.ReadLine().ToUpper());
                if (confirmacao == 'S')
                {
                    Fornecedor.SalvarFornecedores(fornecedores, arquivo);
                }
                break;

            case '4':
                Console.WriteLine("Deseja alterar o fornecedor a ser modificado? (S/N)");
                confirmacao = char.Parse(Console.ReadLine().ToUpper());
                if (confirmacao == 'S')
                {
                    AlterarFornecedor(fornecedores, arquivo, null);
                }
                break;

            case '0':
                Console.Clear();
                if (!salvo)
                {
                    Console.WriteLine("Tem certeza que deseja sair sem salvar? (S/N)");
                    confirmacao = char.Parse(Console.ReadLine().ToUpper());
                    if (confirmacao == 'N')
                    {
                        Fornecedor.SalvarFornecedores(fornecedores, arquivo);
                    }
                }
                IniciarFornecedor();
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }

    #endregion

    #region Materia Prima
    public static void IniciarMateriaPrima()
    {
        cabecalhoMenuMateriaPrima();
        var menuMateriaPrima = new List<string>()
    {
        "1 - Cadastrar",
        "2 - Buscar",
        "3 - Listar todos",
        "4 - Editar",
        "5 - Ativar/Inativar",
        "0 - Voltar",
    };

        bool sair = false;
        while (!sair)
        {
            cabecalhoMenuMateriaPrima();
            switch (Utils.CriarMenu(menuMateriaPrima))
            {
                case '1': //cadastrar materia prima            
                    string nome;
                    while (true)
                    {
                        while (true)
                        {
                            cabecalhoSubMenu("Cadastrar");
                            Console.Write("Digite o nome da materia prima: ");
                            nome = Console.ReadLine();
                            nome = Regex.Replace(nome, @"\s+", " ").Trim();
                            if (nome.Length >= 3)
                                break;
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("Nome Inválido! tente novamente (minimo 3 caracters)\n");
                            }

                        }
                        MateriaPrima materiaPrima = new(nome);
                        cabecalhoSubMenu("Cadastrar");
                        Console.WriteLine("Materia Prima cadastrada com sucesso!\n");
                        Console.WriteLine(materiaPrima.ToString());

                        Console.Write("Deseja cadastrar outro item? (S/N): ");
                        string opcao = (Console.ReadLine()).ToUpper();
                        if (opcao.Length > 0)
                        {
                            if (opcao[0] == 'S')
                                continue;

                            if (opcao[0] == 'N')
                            {
                                Console.WriteLine("\nVoltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;
                            }
                        }

                        Console.WriteLine("\nOpcao inválida. Voltando...");
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;

                    }

                    break;

                case '2': //buscar materia prima
                    while (true)
                    {
                        cabecalhoSubMenu("Buscar");
                        Console.Write("Digite a chave para buscar. (ex: MP0000): ");
                        var result = MateriaPrima.LocalizarPorChaveString(Console.ReadLine());
                        if (result.Count == 0)
                        {
                            Console.WriteLine("\nRegistro não encontrado.\n");
                        }
                        else
                        {
                            Console.Write(result[0].ToString());
                        }
                        Console.Write("\nDeseja buscar outro registro? (S/N): ");
                        string opcao = (Console.ReadLine()).ToUpper();

                        if (opcao.Length > 0)
                        {
                            if (opcao[0] == 'S')
                                continue;

                            if (opcao[0] == 'N')
                            {
                                Console.WriteLine("\nVoltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;
                            }

                        }
                        Console.WriteLine("\nOpcao inválida. Voltando...");
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;



                    }
                    break;

                case '3':
                    Utils.mostrarInformacoes(MateriaPrima.buscarTodosRegistros());
                    break;

                case '4':
                    while (true)
                    {
                        cabecalhoSubMenu("Editar");
                        Console.Write("Digite a chave para editar. (ex: MP0000): ");
                        string idBusca = Console.ReadLine();
                        var result = MateriaPrima.LocalizarPorChaveString(idBusca);
                        if (result.Count == 0)
                        {
                            Console.WriteLine("Registro não encontrado.\n");
                        }
                        else
                        {
                            string novoNome;
                            cabecalhoSubMenu("Editar");
                            Console.WriteLine("item a ser editado: " + result[0].ToString());
                            while (true)
                            {
                                Console.Write("Digite o novo nome: ");
                                novoNome = Console.ReadLine();
                                novoNome = Regex.Replace(novoNome, @"\s+", " ").Trim();
                                if (novoNome.Length >= 3)
                                    break;
                                else
                                {
                                    cabecalhoSubMenu("Editar");
                                    Console.WriteLine("item a editar: " + result[0].ToString());
                                    Console.WriteLine("Nome Inválido! tente novamente (minimo 3 caracters)\n");
                                }
                            }
                            MateriaPrima.EditarNomePorChaveString(idBusca, novoNome);
                            Console.WriteLine("\nItem editado com sucesso!\n");

                        }
                        Console.Write("Deseja editar outro registro? (S/N): ");
                        string opcao = (Console.ReadLine()).ToUpper();
                        if (opcao.Length > 0)
                        {
                            if (opcao[0] == 'S')
                                continue;

                            if (opcao[0] == 'N')
                            {
                                Console.WriteLine("\nVoltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;
                            }

                        }

                        Console.WriteLine("\nOpcao inválida. Voltando...");
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;

                    }
                    break;

                case '5':
                    cabecalhoSubMenu("Ativar/Inativar");
                    var subMenuAtivarInativar = new List<string>()
                {
                    "1 - Ativar",
                    "2 - Inativar",
                    "0 - Voltar",
                };
                    switch (Utils.CriarMenu(subMenuAtivarInativar))
                    {
                        case '1':
                            while (true)
                            {
                                cabecalhoSubMenu("Ativar");
                                Console.Write("Digite a chave para ativar. (ex: MP0000): ");
                                string idBusca = Console.ReadLine();
                                var result = MateriaPrima.LocalizarPorChaveString(idBusca);
                                if (result.Count == 0)
                                {
                                    Console.WriteLine("Registro não encontrado.\n");
                                }
                                else
                                {
                                    int idInt = int.Parse(idBusca.Substring(2, 4));
                                    cabecalhoSubMenu("Ativar");

                                    MateriaPrima.AtivarItem(idInt);
                                    Console.WriteLine(result[0].ToString());
                                    Console.WriteLine("Nova situação: A");
                                }
                                Console.Write("Deseja ativar outro registro? (S/N): ");
                                string opcao = (Console.ReadLine()).ToUpper();
                                if (opcao.Length > 0)
                                {
                                    if (opcao[0] == 'S')
                                        continue;

                                    if (opcao[0] == 'N')
                                    {
                                        Console.WriteLine("\nVoltando...");
                                        Thread.Sleep(1000);
                                        Console.Clear();
                                        break;
                                    }
                                }

                                Console.WriteLine("\nOpcao inválida. Voltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;

                            }
                            break;
                        case '2':
                            while (true)
                            {
                                cabecalhoSubMenu("Inativar");
                                Console.Write("Digite a chave para inativar. (ex: MP0000): ");
                                string idBusca = Console.ReadLine();
                                var result = MateriaPrima.LocalizarPorChaveString(idBusca);
                                if (result.Count == 0)
                                {
                                    Console.WriteLine("Registro não encontrado.\n");
                                }
                                else
                                {
                                    int idInt = int.Parse(idBusca.Substring(2, 4));
                                    cabecalhoSubMenu("Inativar");

                                    MateriaPrima.InativarItem(idInt);
                                    Console.WriteLine(result[0].ToString());
                                    Console.WriteLine("Nova situação: I");
                                }
                                Console.Write("Deseja inativar outro registro? (S/N): ");
                                string opcao = (Console.ReadLine()).ToUpper();
                                if (opcao.Length > 0)
                                {
                                    if (opcao[0] == 'S')
                                        continue;

                                    if (opcao[0] == 'N')
                                    {
                                        Console.WriteLine("\nVoltando...");
                                        Thread.Sleep(1000);
                                        Console.Clear();
                                        break;
                                    }

                                }

                                Console.WriteLine("\nOpcao inválida. Voltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;

                            }
                            break;
                        case '0':
                            break;
                        default:
                            Console.WriteLine("\nOpcao inválida. Voltando...");
                            Thread.Sleep(1000);
                            Console.Clear();
                            break;
                    }
                    break;

                case '0':
                    sair = true;
                    break;

                default:
                    cabecalhoMenuMateriaPrima();
                    Console.WriteLine("\nOpção inválida! aguarde e tente novamente!\n");
                    Thread.Sleep(1000);
                    break;
            }
        }

        void cabecalhoMenuMateriaPrima()
        {
            Console.Clear();
            Console.WriteLine("\n-------------------MATERIA PRIMA-------------------\n");
        }
        void cabecalhoSubMenu(string span)
        {
            cabecalhoMenuMateriaPrima();
            Console.WriteLine($"\t{span}\n");
        }


    }

    #endregion

    #region Produção
    public static void MenuProducao()
    {
        Producao produzindo = new Producao();
        ItemProducao _itemProducao = new ItemProducao();
        bool continuar = true;
        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("""
                Digite a opção:
                1 - Cadastrar uma nova produção
                2 - Imprimir as produções
                3 - Localizar uma produção
                4 - Excluir uma produção
                5 - Vincular uma matéria-prima a uma produçao
                0 - Sair
                """);

            int opcao = int.Parse(Console.ReadLine());

            string barcode = string.Empty;
            string qtd = string.Empty;
            string matPrima = string.Empty;
            string qtdMatPrima = string.Empty;
            string id = string.Empty;

            switch (opcao)
            {

                case 1:
                    Console.Write("Digite o código de barras(13 digitos): ");
                    barcode = Console.ReadLine();
                    Console.Write("\nDigite a quantidade: ");
                    qtd = Console.ReadLine();
                    produzindo.Cadastrar(barcode, qtd);
                    Thread.Sleep(3000);
                    Console.Clear();
                    break;
                case 2:
                    produzindo.ImpressaoRegistro();
                    break;
                case 3:
                    Console.Write("Digite o ID da produção:");
                    id = Console.ReadLine();
                    id = id.PadLeft(5, '0');
                    produzindo.Localizar(id);
                    Console.ReadLine();
                    Console.Clear();

                    break;
                case 4:
                    Console.Write("Digite o ID da produção:");
                    id = Console.ReadLine();
                    id = id.PadLeft(5, '0');
                    produzindo.Excluir(id);
                    Thread.Sleep(3000);
                    Console.Clear();
                    break;
                case 5:
                    Console.Write("Digite o ID da produção: ");
                    id = Console.ReadLine();
                    id = id.PadLeft(5, '0');
                    Console.Write("\nDigite o identificador da materia-prima utilizada(exemplo: MP0000): ");
                    matPrima = Console.ReadLine();
                    Console.Write("\nDigite a quantidade de materia prima: ");
                    qtdMatPrima = Console.ReadLine();

                    _itemProducao.ListarMateriaPrima(id, matPrima.ToUpper(), qtdMatPrima);
                    Thread.Sleep(3000);
                    Console.Clear();
                    break;
                case 0:
                    continuar = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;

            }
        }
    }
    #endregion

    #region Produto
    public static void IniciarProduto()
    {
        cabecalhoMenuProduto();
        var menuProduto = new List<string>()
    {
        "1 - Cadastrar",
        "2 - Buscar",
        "3 - Listar todos",
        "4 - Editar",
        "5 - Ativar/Inativar",
        "0 - Voltar",
    };

        bool sair = false;
        while (!sair)
        {
            cabecalhoMenuProduto();
            switch (Utils.CriarMenu(menuProduto))
            {
                case '1': //cadastrar produto           
                    string nome;
                    decimal valorVenda;
                    while (true)
                    {
                        while (true)
                        {
                            cabecalhoSubMenu("Cadastrar");
                            Console.Write("Digite o nome do produto: ");
                            nome = Console.ReadLine();
                            nome = Regex.Replace(nome, @"\s+", " ").Trim();
                            if (nome.Length >= 3)
                                break;
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("Nome Inválido! tente novamente (minimo 3 caracters)\n");
                            }

                        }

                        while (true)
                        {
                            Console.Write("Digite o valor de venda do produto ex(12,90): ");
                            string valorVendaString = Console.ReadLine();


                            if (decimal.TryParse(valorVendaString, out decimal valor))
                            {
                                if (valor > 999.99m)
                                {
                                    Console.WriteLine("\nValor acima do permitido (999,99)\n");
                                    continue;
                                }
                                if (valor < 00.01m)
                                {
                                    Console.WriteLine("\nValor abaixo do permitido (00,01)\n");
                                    continue;
                                }
                                valorVenda = valor;
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Valor inválido!");
                            }
                        }

                        Produto produto = new(nome, valorVenda);
                        cabecalhoSubMenu("Cadastrar");
                        Console.WriteLine("Produto cadastrado com sucesso!\n");
                        Console.WriteLine(produto.ToString());

                        Console.Write("Deseja cadastrar outro item? (S/N): ");
                        string opcao = (Console.ReadLine()).ToUpper();
                        if (opcao.Length > 0)
                        {
                            if (opcao[0] == 'S')
                                continue;

                            if (opcao[0] == 'N')
                            {
                                Console.WriteLine("\nVoltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;
                            }
                        }

                        Console.WriteLine("\nOpcao inválida. Voltando...");
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;

                    }

                    break;
                case '2': //buscar materia prima
                    while (true)
                    {
                        cabecalhoSubMenu("Buscar");
                        Console.Write("Digite o codigo de barras para buscar: ");
                        var result = Produto.LocalizarPorCodigoDeBarras(Console.ReadLine());
                        if (result.Count == 0)
                        {
                            Console.WriteLine("\nRegistro não encontrado.\n");
                        }
                        else
                        {
                            Console.Write(result[0].ToString());
                        }
                        Console.Write("\nDeseja buscar outro registro? (S/N): ");
                        string opcao = (Console.ReadLine()).ToUpper();

                        if (opcao.Length > 0)
                        {
                            if (opcao[0] == 'S')
                                continue;

                            if (opcao[0] == 'N')
                            {
                                Console.WriteLine("\nVoltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;
                            }

                        }
                        Console.WriteLine("\nOpcao inválida. Voltando...");
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;
                    }
                    break;
                case '3':
                    Utils.mostrarInformacoes(Produto.buscarTodosRegistros());
                    break;
                case '4':
                    cabecalhoSubMenu("Editar");
                    var subMenuEditar = new List<string>()
                {
                    "1 - Nome",
                    "2 - Valor de venda",
                    "0 - Voltar",
                };
                    switch (Utils.CriarMenu(subMenuEditar))
                    {
                        case '1':
                            while (true)
                            {
                                cabecalhoSubMenu("Editar");
                                Console.Write("Digite o código de barras para editar: ");
                                string codigoDeBarrasBusca = Console.ReadLine();
                                var result = Produto.LocalizarPorCodigoDeBarras(codigoDeBarrasBusca);
                                if (result.Count == 0)
                                {
                                    Console.WriteLine("Registro não encontrado.\n");
                                }
                                else
                                {
                                    string novoNome;
                                    cabecalhoSubMenu("Editar");
                                    Console.WriteLine("item a ser editado: " + result[0].ToString());
                                    while (true)
                                    {
                                        Console.Write("Digite o novo nome: ");
                                        novoNome = Console.ReadLine();
                                        novoNome = Regex.Replace(novoNome, @"\s+", " ").Trim();
                                        if (novoNome.Length >= 3)
                                            break;
                                        else
                                        {
                                            cabecalhoSubMenu("Editar");
                                            Console.WriteLine("item a editar: " + result[0].ToString());
                                            Console.WriteLine("Nome Inválido! tente novamente (minimo 3 caracters)\n");
                                        }
                                    }
                                    Produto.EditarNomePorCodigoDeBarras(codigoDeBarrasBusca, novoNome);
                                    Console.WriteLine("\nItem editado com sucesso!\n");

                                }
                                Console.Write("Deseja editar outro registro? (S/N): ");
                                string opcao = (Console.ReadLine()).ToUpper();
                                if (opcao.Length > 0)
                                {
                                    if (opcao[0] == 'S')
                                        continue;

                                    if (opcao[0] == 'N')
                                    {
                                        Console.WriteLine("\nVoltando...");
                                        Thread.Sleep(1000);
                                        Console.Clear();
                                        break;
                                    }

                                }

                                Console.WriteLine("\nOpcao inválida. Voltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;

                            }
                            break;
                        case '2':
                            while (true)
                            {
                                cabecalhoSubMenu("Editar");
                                Console.Write("Digite o código de barras para editar: ");
                                string codigoDeBarrasBusca = Console.ReadLine();
                                var result = Produto.LocalizarPorCodigoDeBarras(codigoDeBarrasBusca);
                                if (result.Count == 0)
                                {
                                    Console.WriteLine("Registro não encontrado.\n");
                                }
                                else
                                {
                                    decimal valorVenda2;
                                    cabecalhoSubMenu("Editar");
                                    Console.WriteLine("item a ser editado: " + result[0].ToString());

                                    while (true)
                                    {
                                        Console.Write("Digite o valor de venda do produto ex(12,90): ");
                                        string valorVendaString = Console.ReadLine();


                                        if (decimal.TryParse(valorVendaString, out decimal valor))
                                        {
                                            if (valor > 999.99m)
                                            {
                                                Console.WriteLine("\nValor acima do permitido (999,99)\n");
                                                continue;
                                            }
                                            if (valor < 00.01m)
                                            {
                                                Console.WriteLine("\nValor abaixo do permitido (00,01)\n");
                                                continue;
                                            }
                                            valorVenda2 = valor;
                                            break;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Valor inválido!");
                                        }
                                    }
                                    Produto.EditarValorDeVendaPorCodigoDeBarras(codigoDeBarrasBusca, valorVenda2);
                                    Console.WriteLine("\nItem editado com sucesso!\n");

                                }
                                Console.Write("Deseja editar outro registro? (S/N): ");
                                string opcao = (Console.ReadLine()).ToUpper();
                                if (opcao.Length > 0)
                                {
                                    if (opcao[0] == 'S')
                                        continue;

                                    if (opcao[0] == 'N')
                                    {
                                        Console.WriteLine("\nVoltando...");
                                        Thread.Sleep(1000);
                                        Console.Clear();
                                        break;
                                    }

                                }

                                Console.WriteLine("\nOpcao inválida. Voltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;

                            }
                            break;
                        case '0':
                            //Console.WriteLine("\nVoltando...");
                            //Thread.Sleep(2000);
                            //Console.Clear();
                            break;
                        default:
                            Console.WriteLine("\nOpcao inválida. Voltando...");
                            Thread.Sleep(1000);
                            Console.Clear();
                            break;
                    }

                    break;
                case '5':
                    cabecalhoSubMenu("Ativar/Inativar");
                    var subMenuAtivarInativar = new List<string>()
                {
                    "1 - Ativar",
                    "2 - Inativar",
                    "0 - Voltar",
                };
                    switch (Utils.CriarMenu(subMenuAtivarInativar))
                    {
                        case '1':
                            while (true)
                            {
                                cabecalhoSubMenu("Ativar");
                                Console.Write("Digite o codigo de barras para ativar: ");
                                string codigoDeBarrasBusca = Console.ReadLine();
                                var result = Produto.LocalizarPorCodigoDeBarras(codigoDeBarrasBusca);
                                if (result.Count == 0)
                                {
                                    Console.WriteLine("Registro não encontrado.\n");
                                }
                                else
                                {
                                    cabecalhoSubMenu("Ativar");

                                    Produto.AtivarItem(codigoDeBarrasBusca);
                                    Console.WriteLine(result[0].ToString());
                                    Console.WriteLine("Nova situação: A");
                                }
                                Console.Write("Deseja ativar outro registro? (S/N): ");
                                string opcao = (Console.ReadLine()).ToUpper();
                                if (opcao.Length > 0)
                                {
                                    if (opcao[0] == 'S')
                                        continue;

                                    if (opcao[0] == 'N')
                                    {
                                        Console.WriteLine("\nVoltando...");
                                        Thread.Sleep(1000);
                                        Console.Clear();
                                        break;
                                    }
                                }

                                Console.WriteLine("\nOpcao inválida. Voltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;

                            }
                            break;
                        case '2':
                            while (true)
                            {
                                cabecalhoSubMenu("Inativar");
                                Console.Write("Digite o código de barras para inativar: ");
                                string codigoDeBarrasBusca = Console.ReadLine();
                                var result = Produto.LocalizarPorCodigoDeBarras(codigoDeBarrasBusca);
                                if (result.Count == 0)
                                {
                                    Console.WriteLine("Registro não encontrado.\n");
                                }
                                else
                                {
                                    cabecalhoSubMenu("Inativar");

                                    Produto.InativarItem(codigoDeBarrasBusca);
                                    Console.WriteLine(result[0].ToString());
                                    Console.WriteLine("Nova situação: I");
                                }
                                Console.Write("Deseja inativar outro registro? (S/N): ");
                                string opcao = (Console.ReadLine()).ToUpper();
                                if (opcao.Length > 0)
                                {
                                    if (opcao[0] == 'S')
                                        continue;

                                    if (opcao[0] == 'N')
                                    {
                                        Console.WriteLine("\nVoltando...");
                                        Thread.Sleep(1000);
                                        Console.Clear();
                                        break;
                                    }

                                }

                                Console.WriteLine("\nOpcao inválida. Voltando...");
                                Thread.Sleep(1000);
                                Console.Clear();
                                break;

                            }
                            break;
                        case '0':
                            //Console.WriteLine("\nVoltando...");
                            //Thread.Sleep(2000);
                            //Console.Clear();
                            break;
                        default:
                            Console.WriteLine("\nOpcao inválida. Voltando...");
                            Thread.Sleep(1000);
                            Console.Clear();
                            break;
                    }
                    break;
                case '0':
                    sair = true;
                    //Console.WriteLine("\nVoltando...");
                    //Thread.Sleep(1000);
                    //Console.Clear();
                    break;
                default:
                    cabecalhoMenuProduto();
                    Console.WriteLine("\nOpção inválida! aguarde e tente novamente!\n");
                    Thread.Sleep(1000);
                    break;

            }

        }

        void cabecalhoMenuProduto()
        {
            Console.Clear();
            Console.WriteLine("\n-------------------PRODUTO-------------------\n");
        }
        void cabecalhoSubMenu(string span)
        {
            cabecalhoMenuProduto();
            Console.WriteLine($"\t{span}\n");
        }
    }
    #endregion

    #region Venda
    public static void MenuVenda()
    {
        var menuVenda = new List<string>()
    {
        "1 - Cadastrar venda",
        "2 - Localizar venda",
        "3 - Excluir venda e itens",
        "4 - Exibir lista de vendas",
        "5 - Exibir lista de produtos cadastrados",
        "0 - Voltar",
    };

        // Conecta as consultas de Cliente e Produto usadas pela Venda; recarrega os arquivos a cada chamada.
        Venda.ConsultarCliente = cpf =>
            Cliente.CarregaClientes("Clientes.dat").Find(c => c.Cpf == cpf) is Cliente c
                ? (c.Nome, c.DataNascimento, (char)c.Situacao)
                : null;
        Venda.ConsultarProduto = codigo =>
            Produto.LocalizarPorCodigoDeBarras(codigo).FirstOrDefault() is Produto p
                ? (p.Nome, p.ValorVenda, p.Situacao)
                : null;
        Venda.ListarProdutos = () => Produto.buscarTodosRegistros()
            .Select(p => (p.CodigoDeBarras, p.Nome, p.ValorVenda, p.UltimaVenda, p.DataCadastro, p.Situacao));

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== MÓDULO DE VENDAS ===");

            try
            {
                switch (Utils.CriarMenu(menuVenda))
                {
                    case '1':
                        Venda.CadastrarVendaNoMenu();
                        Venda.PausarMenu();
                        break;

                    case '2':
                        Venda.LocalizarVendaNoMenu();
                        Venda.PausarMenu();
                        break;

                    case '3':
                        Venda.ExcluirVendaNoMenu();
                        Venda.PausarMenu();
                        break;

                    case '4':
                        Venda.ExibirLista();
                        Venda.PausarMenu();
                        break;

                    case '5':
                        Venda.ExibirListaProdutos();
                        Venda.PausarMenu();
                        break;

                    case '0':
                        return;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Venda.PausarMenu();
                        break;
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operação cancelada. Voltando ao menu principal.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
                Venda.PausarMenu();
            }
        }
    }

    #endregion
    public static void cabecalhoMenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("====================================================\n===================MENU PRINCIPAL===================\n");
    }

}


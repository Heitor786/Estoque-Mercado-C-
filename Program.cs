Dictionary<string, List<int>> listaProdutos = new Dictionary<string, List<int>>();
listaProdutos.Add("Melancia", new List<int>{9});
listaProdutos.Add("Maçã", new List<int>{30});
listaProdutos.Add("Manga", new List<int>{15});
listaProdutos.Add("Laranja", new List<int>{60});

void txtMenus(string titulo)
{
    Console.Clear();
    int quantLetras = titulo.Length;
    string asteristicos = string.Empty.PadLeft(quantLetras, '*');
    Console.WriteLine(asteristicos + "\n" + titulo + "\n" + asteristicos + "\n");
}

void apresentacaoEstoque()
{
    string txtMercado = @"
███████╗░██████╗████████╗░█████╗░░██████╗░██╗░░░██╗███████╗
██╔════╝██╔════╝╚══██╔══╝██╔══██╗██╔═══██╗██║░░░██║██╔════╝
█████╗░░╚█████╗░░░░██║░░░██║░░██║██║██╗██║██║░░░██║█████╗░░
██╔══╝░░░╚═══██╗░░░██║░░░██║░░██║╚██████╔╝██║░░░██║██╔══╝░░
███████╗██████╔╝░░░██║░░░╚█████╔╝░╚═██╔═╝░╚██████╔╝███████╗
╚══════╝╚═════╝░░░░╚═╝░░░░╚════╝░░░░╚═╝░░░░╚═════╝░╚══════╝";
    string txtMercado2 = "\nMENU DE ESTOQUE";
    Console.WriteLine(txtMercado);
    Console.WriteLine(txtMercado2);
}

void menuEstoque()
{
    apresentacaoEstoque();
    Console.WriteLine("[1] Adicionar produtos novos");
    Console.WriteLine("[2] Adicionar quantidade do produto");
    Console.WriteLine("[3] Quantidade no estoque do produto");
    Console.WriteLine("[4] Verificar todos os produtos e quantidades");
    Console.WriteLine("[0] Desejo sair do programa");
    Console.Write("\nDigite qual opção deseja verificar: ");
    int opçaoMenu = int.Parse(Console.ReadLine()!);
    switch (opçaoMenu)
    {
        case 1:
            addProdutos();
            break;
        case 2:
            addQuantProdutos();
            break;
        case 3:
            quantProdutos();
            break;
        case 4:
            todosProdutos();
            break;
        case 0:
            Console.WriteLine("Volte Sempre!!!");
            Thread.Sleep(3000);
            Console.Clear();
            break;
        default:
            Console.WriteLine("Opção invalida");
            Console.WriteLine("O programa esta sendo reiniciado");
            Thread.Sleep(2000);
            Console.Clear();
            menuEstoque();
            break;
    }
}

void addProdutos()
{
    txtMenus("ADD PRODUTO");
    Console.Write("Qual produto deseja adicionar?: ");
    string nomeProduto = Console.ReadLine()!;
    listaProdutos.Add(nomeProduto, new List<int>());
    Console.WriteLine("O produto foi registrado com SUCESSO!!!");
    Console.WriteLine("Deseja adicionar outro produto? \n[1] Sim   [2]Não");
    int escolhaAddProduto = int.Parse(Console.ReadLine()!);
    if (escolhaAddProduto == 1)
    {
        addProdutos();
    }
    else if (escolhaAddProduto == 2)
    {
        Console.WriteLine("Voltando ao Menu Principal");
        Thread.Sleep(2000);
        Console.Clear();
        menuEstoque();
    }
}

void addQuantProdutos()
{
    txtMenus("ADD QUANTIDADE");
    Console.WriteLine("\n Qual produto deseja adicionar a quantidade?");
    string nomeProduto = Console.ReadLine()!;
    if (listaProdutos.ContainsKey(nomeProduto))
    {
        Console.WriteLine("Qual a quantidade do produto?");
        int quantEstoque = int.Parse(Console.ReadLine()!);
        listaProdutos[nomeProduto].Add(quantEstoque);
        Console.WriteLine("Quantidade adicionada com SUCESSO!!!");
        Console.WriteLine("Voltando para o Menu Principal");
        Thread.Sleep(2000);
        Console.Clear();
        menuEstoque();
    }
    else
    {
        Console.WriteLine("Esse produto não esta cadastrado. Deseja cadastrar ele? [1]SIM [2]NÃO");
        int escolhaAddQuantidade = int.Parse(Console.ReadLine()!);
        if (escolhaAddQuantidade == 1)
        {
            addProdutos();
        }
        else if (escolhaAddQuantidade == 2)
        {
            Console.WriteLine("Voltando para o Menu Principal");
            Thread.Sleep(2000);
            Console.Clear();
            menuEstoque();
        }
    }
}

void quantProdutos()
{
    txtMenus("VERIFICAÇÃO DE QUANTIDADE");
    Console.WriteLine("Qual produto deseja verificar a quantidade?: ");
    string nomeProduto = Console.ReadLine()!;
    if (listaProdutos.ContainsKey(nomeProduto))
    {
        List<int> produtoQuantidade = listaProdutos[nomeProduto];
        int totalQuantidade = produtoQuantidade.Sum();
        Console.WriteLine($"Produto: {nomeProduto} \n Quantidade: {totalQuantidade}");
        Console.WriteLine("\n Precione qualquer tecla para sair");
        Console.ReadKey();
        Console.Clear();
        menuEstoque();
    }
    else
    {
        Console.WriteLine("Produto indisponivel\nVoltando para o Menu Principal");
        Thread.Sleep(2000);
        Console.Clear();
        menuEstoque();
    }
}

void todosProdutos()
{
    txtMenus("ESTOQUE GERAL");
    foreach (var produto in listaProdutos)
    {
        string nomeProduto = produto.Key;
        List<int> quantidades = produto.Value;
        int totalQuantidade = quantidades.Sum();
        Console.WriteLine($"Produto: {nomeProduto}   Quantidade: {totalQuantidade}");
    }
    Console.WriteLine("\nPressione qualquer tecla para voltar ao Menu Principal");
    Console.ReadKey();  
    Console.Clear();
    menuEstoque();
}

menuEstoque();
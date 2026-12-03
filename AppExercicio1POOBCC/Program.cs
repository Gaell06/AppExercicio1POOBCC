using AppExercicio1POOBCC.Model;
//Criação do objeto cliente instanciado a classe cliente
Cliente cliente = new Cliente();

Console.WriteLine("Informe o CPF do CLiente");
cliente.cpf = Console.ReadLine();

Console.WriteLine("Informe o Nome do CLiente");
cliente.nome = Console.ReadLine();

Console.WriteLine("Informe a CNH do CLiente");
cliente.cnh = Console.ReadLine();

Console.WriteLine($"Dados do Cliente\r\n" +
    $"Nome: {cliente.nome}\r\n" +
    $"CPF: {cliente.cpf}\r\n" +
    $"CNH: {cliente.cnh}\r\n");

Carro carro = new Carro();

Console.WriteLine("Informe a Placa do Carro");
carro.placa = Console.ReadLine();

Console.WriteLine("Informe a Fabricante do Carro");
carro.fabricante = Console.ReadLine();

Console.WriteLine("Informe a Modelo do Carro");
carro.modelo = Console.ReadLine();

Console.WriteLine("Informe a Ano do Carro");
carro.ano = Convert.ToInt32(Console.ReadLine();

Console.WriteLine("Informe a Cor do Carro");
carro.cor = Console.ReadLine();

Console.WriteLine("Informe a Valor da Diaria do Carro");
carro.valorDiaria = Convert.ToDouble(Console.ReadLine();


Console.WriteLine($"Dados do Carro\r\n" +
    $"Placa{carro.placa}\r\n" +
    $"Fabricante: {carro.fabricante}\r\n" +
    $"Modelo{carro.modelo}\r\n" +
    $"ano{carro.ano}\r\n" +
    $"cor: {carro.cor}\r\n" +
    $"Valor Diario{carro.valorDiaria}\r\n");

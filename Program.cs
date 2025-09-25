string nome, sobrenome; 
Console.Write("Digite seu primeiro nome: "); 
nome = Console.ReadLine(); 
Console.Write("Digite seu sobrenome: "); 
sobrenome = Console.ReadLine(); 
Console.Write("Nome completo: "); 
Console.WriteLine($"{nome} {sobrenome}"); 
Console.Write("Nome de Catálogo: "); 
Console.WriteLine($"{sobrenome.ToUpper()}, {nome}");
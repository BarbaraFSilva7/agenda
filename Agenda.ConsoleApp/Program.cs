using Agenda.ConsoleApp.Entities;

Console.WriteLine("Bem-Vindo ao sistema agenda!");

Profissional maria = new Profissional();

    maria.Id = 1;
    maria.Nome = "Maria Oliveira";
    maria.Email = "maria@exemplo.com";
    maria.Especialidade = "Fisioterapia";

Profissional ana = new Profissional();
    ana.Id = 2;
    ana.Nome = "Ana Santos";
    ana.Email = "ana@exemplo.com";
    ana.Especialidade = "Psicologia";

//Object Initializer (inicializador de objeto)
Profissional pedro = new Profissional()
{
    Id = 3,
    Nome = "Pedro Almeida",
    Email = "pedro@exemplo.com",
    Especialidade = "Nutrição"
};
    

Console.WriteLine($"{ maria.Nome} - {maria.Especialidade}");
Console.WriteLine($"{ana.Nome} - {ana.Especialidade}");
Console.WriteLine($"{pedro.Nome} - {pedro.Especialidade}");
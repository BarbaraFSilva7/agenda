using Agenda.ConsoleApp.Entities;

Console.WriteLine("Welcome to Agenda system!");

Professional maria = new Professional();

    maria.Id = 1;
    maria.Name = "Maria Oliveira";
    maria.Email = "maria@example.com";
    maria.Specialty = "Physical Therapy";

Professional ana = new Professional();
    ana.Id = 2;
    ana.Name = "Ana Santos";
    ana.Email = "ana@example.com";
    ana.Specialty = "Psychology";

//Object Initializer 
Professional pedro = new Professional()
{
    Id = 3,
    Name = "Pedro Almeida",
    Email = "pedro@example.com",
    Specialty = "Nutrition"
};
    

Console.WriteLine($"{ maria.Name} - {maria.Specialty}");
Console.WriteLine($"{ana.Name} - {ana.Specialty}");
Console.WriteLine($"{pedro.Name} - {pedro.Specialty}");
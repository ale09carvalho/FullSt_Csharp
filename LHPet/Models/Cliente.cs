namespace LHPet.Models;
// uma especie de rotulo para que consiga chamar de algum lugar que estiver trabalha com a classe

public class Cliente
{
    //  são criados os atributos de Cliente e seus getters e setters
    public int Id { get; set; }
    public string? Nome { get; set; }
    public string? Cpf { get; set; }
    public string? Email { get; set; }
    public string? Paciente { get; set; }

    // é criado o Construtor do model Cliente e determinado quais parâmetros são necessários na criação das instâncias.
    public Cliente(int id, string nome, string cpf, string email, string paciente)
    {
        this.Id = id;
        this.Nome = nome;
        this.Cpf = cpf;
        this.Email = email;
        this.Paciente = paciente;
    }

}
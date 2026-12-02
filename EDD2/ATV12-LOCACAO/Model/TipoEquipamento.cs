namespace ATV12_LOCACAO.Model;

public class TipoEquipamento
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public double ValorDiaria { get; set; }

    public TipoEquipamento(int id, string nome, double valorDiaria)
    {
        Id = id;
        Nome = nome;
        ValorDiaria = valorDiaria;
    }
    
    public int QuantidadeDisponivel () => Itens.Count(i => !i.Avariado);
}
namespace ATV12_LOCACAO.Model;

public class Contrato
{
    public int Id { get; set; }
    public DateTime DataSaida { get; set; }
    public DateTime DataRetorno { get; set; }
    public bool Liberado { get; set; }
    public List<ItemContrato> ItensContratados { get; } = new();
    public Stack<Equipamento> ItensLiberados { get; } = new();

    public Contrato(int id, DateTime dataSaida, DateTime dataRetorno)
    {
        Id = id;
        DataSaida = dataSaida;
        DataRetorno = dataRetorno;
        Liberado = false;
    }

    public int CalcularDiarias()
    {
        int dias = (DataRetorno.Date - DataSaida.Date).Days;
        return dias < 1 ? 1 : dias;
    }

    public double CalcularValorTotal()
    {
        int diarias = CalcularDiarias();
        double somaDiarias = ItensContratados.Sum(i => i.Quantidade * i.Tipo.ValorDiaria);
        return diarias * somaDiarias;
    }
}
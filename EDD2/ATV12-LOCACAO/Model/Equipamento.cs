namespace ATV12_LOCACAO.Model;

public class Equipamento
{
    public int Id { get; set; }
    public int TipoId { get; set; }
    public bool Avariado { get; set; }

    public Equipamento(int id, int tipoId)
    {
        Id = id;
        TipoId = tipoId;
        Avariado = false;
    }
    public override string ToString()
    {
        string status = Avariado ? "AVARIADO" : "Disponível";
        return $"Patrimônio #{Id} [{status}]";
    }
}
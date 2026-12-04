namespace ProjetoLocacao
{
    public class Item
    {
        public int Patrimonio { get; set; }
        public bool Avariado { get; set; }

        public Item(int patrimonio)
        {
            Patrimonio = patrimonio;
            Avariado = false;
        }

        public override string ToString()
        {
            string estado = Avariado ? "Avariado" : "Disponível";

            return "Patrimônio: " + Patrimonio + " - " + estado;
        }
    }
}

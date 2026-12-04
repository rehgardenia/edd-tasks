using System.Collections.Generic;

namespace ProjetoLocacao
{
    public class Equipamento
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal ValorDiaria { get; set; }
        public List<Item> Itens { get; set; }
        public Queue<Item> Disponiveis { get; set; }

        public Equipamento(int id, string nome, decimal valorDiaria)
        {
            Id = id;
            Nome = nome;
            ValorDiaria = valorDiaria;
            Itens = new List<Item>();
            Disponiveis = new Queue<Item>();
        }

        public void AdicionarItem(Item item)
        {
            Itens.Add(item);
            Disponiveis.Enqueue(item);
        }

        public override string ToString()
        {
            return Id + " - " + Nome +
                   " - Diária: R$ " + ValorDiaria +
                   " - Itens: " + Itens.Count;
        }
    }
}

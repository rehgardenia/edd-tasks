using System;
using System.Collections.Generic;

namespace ProjetoLocacao
{
    public class Contrato
    {
        public int Id { get; set; }
        public DateTime DataSaida { get; set; }
        public DateTime DataRetorno { get; set; }

        public Dictionary<int, int> Equipamentos { get; set; }
        public Stack<Item> ItensRetirados { get; set; }

        public Contrato(int id, DateTime saida, DateTime retorno)
        {
            Id = id;
            DataSaida = saida;
            DataRetorno = retorno;

            Equipamentos = new Dictionary<int, int>();
            ItensRetirados = new Stack<Item>();
        }

        public decimal CalcularValor(Locadora locadora)
        {
            int dias = (DataRetorno - DataSaida).Days;

            if (dias < 1)
                dias = 1;

            decimal total = 0;

            foreach (var equipamento in Equipamentos)
            {
                Equipamento tipo = locadora.BuscarEquipamento(equipamento.Key);

                total += tipo.ValorDiaria * equipamento.Value * dias;
            }

            return total;
        }

        public override string ToString()
        {
            return "Contrato " + Id +
                   " - Saída: " + DataSaida.ToString("dd/MM/yyyy") +
                   " - Retorno: " + DataRetorno.ToString("dd/MM/yyyy");
        }
    }
}

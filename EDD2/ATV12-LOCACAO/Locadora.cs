using System.Collections.Generic;

namespace ProjetoLocacao
{
    public class Locadora
    {
        public List<Equipamento> Equipamentos { get; set; }
        public List<Contrato> Contratos { get; set; }
        public List<Contrato> Liberados { get; set; }

        public Locadora()
        {
            Equipamentos = new List<Equipamento>();
            Contratos = new List<Contrato>();
            Liberados = new List<Contrato>();
        }

        public void AdicionarEquipamento(Equipamento equipamento)
        {
            Equipamentos.Add(equipamento);
        }

        public Equipamento BuscarEquipamento(int id)
        {
            return Equipamentos.Find(e => e.Id == id);
        }

        public Contrato BuscarContrato(int id)
        {
            return Contratos.Find(c => c.Id == id);
        }

        public Contrato BuscarLiberado(int id)
        {
            return Liberados.Find(c => c.Id == id);
        }

        public bool LiberarContrato(Contrato contrato)
        {
            foreach (var solicitacao in contrato.Equipamentos)
            {
                Equipamento equipamento = BuscarEquipamento(solicitacao.Key);

                if (equipamento == null ||
                    equipamento.Disponiveis.Count < solicitacao.Value)
                {
                    return false;
                }
            }

            foreach (var solicitacao in contrato.Equipamentos)
            {
                Equipamento equipamento = BuscarEquipamento(solicitacao.Key);

                for (int i = 0; i < solicitacao.Value; i++)
                {
                    Item item = equipamento.Disponiveis.Dequeue();
                    contrato.ItensRetirados.Push(item);
                }
            }

            Contratos.Remove(contrato);
            Liberados.Add(contrato);

            return true;
        }

        public Item ProximaDevolucao(Contrato contrato)
        {
            if (contrato.ItensRetirados.Count == 0)
                return null;

            return contrato.ItensRetirados.Peek();
        }

        public void DevolverItem(Contrato contrato, bool avariado)
        {
            Item item = contrato.ItensRetirados.Pop();
            item.Avariado = avariado;

            if (!avariado)
            {
                foreach (Equipamento equipamento in Equipamentos)
                {
                    if (equipamento.Itens.Contains(item))
                    {
                        equipamento.Disponiveis.Enqueue(item);
                        break;
                    }
                }
            }
        }

        public bool FinalizarDevolucao(Contrato contrato)
        {
            if (contrato.ItensRetirados.Count != 0)
                return false;

            Liberados.Remove(contrato);
            return true;
        }
    }
}

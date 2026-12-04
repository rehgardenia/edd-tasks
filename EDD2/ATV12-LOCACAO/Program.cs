using System;
using System.Globalization;

namespace ProjetoLocacao
{
    internal class Program
    {
        static Locadora locadora = new Locadora();
        static int proximoContrato = 1;

        static void Main(string[] args)
        {
            int opcao;

            do
            {
                Console.WriteLine("\n--- SISTEMA DE LOCAÇÃO ---");
                Console.WriteLine("1 - Cadastrar tipo de equipamento");
                Console.WriteLine("2 - Consultar tipo de equipamento");
                Console.WriteLine("3 - Cadastrar equipamento");
                Console.WriteLine("4 - Registrar contrato de locação");
                Console.WriteLine("5 - Consultar contratos");
                Console.WriteLine("6 - Liberar contrato");
                Console.WriteLine("7 - Consultar contratos liberados");
                Console.WriteLine("8 - Devolver equipamentos");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                    opcao = -1;

                switch (opcao)
                {
                    case 1:
                        CadastrarTipo();
                        break;

                    case 2:
                        ConsultarTipo();
                        break;

                    case 3:
                        CadastrarEquipamento();
                        break;

                    case 4:
                        RegistrarContrato();
                        break;

                    case 5:
                        ConsultarContratos();
                        break;

                    case 6:
                        LiberarContrato();
                        break;

                    case 7:
                        ConsultarLiberados();
                        break;

                    case 8:
                        DevolverEquipamentos();
                        break;

                    case 0:
                        Console.WriteLine("Programa encerrado.");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

            } while (opcao != 0);
        }

        static void CadastrarTipo()
        {
            Console.Write("ID do tipo: ");

            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            if (locadora.BuscarEquipamento(id) != null)
            {
                Console.WriteLine("Tipo já cadastrado.");
                return;
            }

            Console.Write("Nome do equipamento: ");
            string nome = Console.ReadLine();

            Console.Write("Valor da diária: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal valor) || valor <= 0)
            {
                Console.WriteLine("Valor inválido.");
                return;
            }

            locadora.AdicionarEquipamento(
                new Equipamento(id, nome, valor));

            Console.WriteLine("Tipo cadastrado com sucesso.");
        }

        static void ConsultarTipo()
        {
            Console.Write("ID do tipo: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
                return;

            Equipamento equipamento = locadora.BuscarEquipamento(id);

            if (equipamento == null)
            {
                Console.WriteLine("Equipamento não encontrado.");
                return;
            }

            Console.WriteLine("\n" + equipamento);
            Console.WriteLine("Itens cadastrados:");

            foreach (Item item in equipamento.Itens)
            {
                string estado;

                if (item.Avariado)
                    estado = "Avariado";
                else if (equipamento.Disponiveis.Contains(item))
                    estado = "Disponível";
                else
                    estado = "Locado";

                Console.WriteLine(
                    "Patrimônio: " + item.Patrimonio + " - " + estado);
            }
        }

        static void CadastrarEquipamento()
        {
            Console.Write("ID do tipo de equipamento: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
                return;

            Equipamento equipamento = locadora.BuscarEquipamento(id);

            if (equipamento == null)
            {
                Console.WriteLine("Tipo não encontrado.");
                return;
            }

            Console.Write("Número do patrimônio: ");

            if (!int.TryParse(Console.ReadLine(), out int patrimonio) ||
                patrimonio <= 0)
            {
                Console.WriteLine("Patrimônio inválido.");
                return;
            }

            foreach (Equipamento tipo in locadora.Equipamentos)
            {
                foreach (Item item in tipo.Itens)
                {
                    if (item.Patrimonio == patrimonio)
                    {
                        Console.WriteLine("Patrimônio já cadastrado.");
                        return;
                    }
                }
            }

            equipamento.AdicionarItem(new Item(patrimonio));

            Console.WriteLine("Equipamento cadastrado.");
        }

        static void RegistrarContrato()
        {
            Console.Write("Data de saída (dd/MM/yyyy): ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(), "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime saida))
            {
                Console.WriteLine("Data inválida.");
                return;
            }

            Console.Write("Data de retorno (dd/MM/yyyy): ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(), "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime retorno) ||
                retorno < saida)
            {
                Console.WriteLine("Data de retorno inválida.");
                return;
            }

            Contrato contrato = new Contrato(
                proximoContrato++, saida, retorno);

            int idEquipamento;

            do
            {
                Console.WriteLine("\nTipos cadastrados:");

                foreach (Equipamento equipamento in locadora.Equipamentos)
                    Console.WriteLine(equipamento);

                Console.Write("ID do tipo (0 para finalizar): ");

                if (!int.TryParse(Console.ReadLine(), out idEquipamento))
                    return;

                if (idEquipamento == 0)
                    break;

                Equipamento tipo = locadora.BuscarEquipamento(idEquipamento);

                if (tipo == null)
                {
                    Console.WriteLine("Tipo não encontrado.");
                    continue;
                }

                Console.Write("Quantidade desejada: ");

                if (!int.TryParse(Console.ReadLine(), out int quantidade) ||
                    quantidade <= 0)
                {
                    Console.WriteLine("Quantidade inválida.");
                    continue;
                }

                if (contrato.Equipamentos.ContainsKey(idEquipamento))
                    contrato.Equipamentos[idEquipamento] += quantidade;
                else
                    contrato.Equipamentos.Add(idEquipamento, quantidade);

            } while (idEquipamento != 0);

            if (contrato.Equipamentos.Count == 0)
            {
                Console.WriteLine("Contrato sem equipamentos.");
                return;
            }

            locadora.Contratos.Add(contrato);

            Console.WriteLine("Contrato registrado: " + contrato.Id);
        }

        static void ConsultarContratos()
        {
            if (locadora.Contratos.Count == 0)
            {
                Console.WriteLine("Não existem contratos pendentes.");
                return;
            }

            foreach (Contrato contrato in locadora.Contratos)
            {
                Console.WriteLine("\n" + contrato);

                foreach (var solicitacao in contrato.Equipamentos)
                {
                    Equipamento tipo =
                        locadora.BuscarEquipamento(solicitacao.Key);

                    Console.WriteLine(
                        tipo.Nome + " - Quantidade: " + solicitacao.Value);
                }
            }
        }

        static void LiberarContrato()
        {
            Console.Write("Número do contrato: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
                return;

            Contrato contrato = locadora.BuscarContrato(id);

            if (contrato == null)
            {
                Console.WriteLine("Contrato não encontrado.");
                return;
            }

            if (locadora.LiberarContrato(contrato))
                Console.WriteLine("Contrato liberado com sucesso.");
            else
                Console.WriteLine("Não há equipamentos suficientes em estoque.");
        }

        static void ConsultarLiberados()
        {
            if (locadora.Liberados.Count == 0)
            {
                Console.WriteLine("Não existem contratos liberados.");
                return;
            }

            foreach (Contrato contrato in locadora.Liberados)
            {
                Console.WriteLine("\n" + contrato);
                Console.WriteLine("Itens retirados:");

                foreach (Item item in contrato.ItensRetirados)
                    Console.WriteLine("Patrimônio: " + item.Patrimonio);
            }
        }

        static void DevolverEquipamentos()
        {
            Console.Write("Número do contrato: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
                return;

            Contrato contrato = locadora.BuscarLiberado(id);

            if (contrato == null)
            {
                Console.WriteLine("Contrato liberado não encontrado.");
                return;
            }

            while (contrato.ItensRetirados.Count > 0)
            {
                Item item = locadora.ProximaDevolucao(contrato);

                Console.WriteLine(
                    "\nPróximo equipamento: " + item.Patrimonio);

                Console.Write("O equipamento está avariado? (S/N): ");
                string resposta = Console.ReadLine().ToUpper();

                if (resposta != "S" && resposta != "N")
                {
                    Console.WriteLine("Resposta inválida.");
                    continue;
                }

                locadora.DevolverItem(contrato, resposta == "S");

                Console.WriteLine("Devolução registrada.");
            }

            decimal valor = contrato.CalcularValor(locadora);

            locadora.FinalizarDevolucao(contrato);

            Console.WriteLine("\nTodos os equipamentos foram devolvidos.");
            Console.WriteLine("Valor total da locação: R$ " + valor.ToString("F2"));
            Console.WriteLine("Contrato finalizado.");
        }
    }
}

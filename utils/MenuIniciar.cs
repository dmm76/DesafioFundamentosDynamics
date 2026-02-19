using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioFundamentos.utils
{
    public class MenuIniciar
    {
        public void ExibirMenu()
        {
            Console.WriteLine("Bem-vindo ao sistema de estacionamento!");

            Console.WriteLine("Digite o preço inicial para estacionar:");
            decimal precoInicial = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Digite o preço por hora para estacionar:");
            decimal precoPorHora = Convert.ToDecimal(Console.ReadLine());
            var estacionamento = new Models.Estacionamento(precoInicial, precoPorHora);
            var opcao = string.Empty;
            while (opcao != "4")
            {
                Console.Clear();
                Console.WriteLine("Escolha uma opção:");
                Console.WriteLine("1 - Cadastrar veículo");
                Console.WriteLine("2 - Remover veículo");
                Console.WriteLine("3 - Listar veículos estacionados");
                Console.WriteLine("4 - Sair");

                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":

                        estacionamento.AdicionarVeiculo();
                        break;
                    case "2":

                        estacionamento.RemoverVeiculo();
                        break;
                    case "3":

                        estacionamento.ListarVeiculos();
                        break;
                    case "4":
                        Console.WriteLine("Saindo do sistema. Obrigado por usar!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }
    }
}

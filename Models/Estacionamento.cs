using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioFundamentos.Models
{
    public class Estacionamento
    {
        private decimal PrecoInicial = 0;
        private decimal PrecoPorHora = 0;
        private List<string> veiculos = new List<string>();

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            PrecoInicial = AdicionarPrecoInicial(precoInicial);
            PrecoPorHora = AdicionarPrecoPorHora(precoPorHora);
        }

        public decimal AdicionarPrecoInicial(decimal precoInicial)
        {
            if (precoInicial < 0)
            {
                Console.WriteLine("Preço inicial não pode ser negativo. Tente novamente.");
                return 0;
            }
            return precoInicial;
        }

        public decimal AdicionarPrecoPorHora(decimal precoPorHora)
        {
            if (precoPorHora < 0)
            {
                Console.WriteLine("Preço por hora não pode ser negativo. Tente novamente.");
                return 0;
            }
            return precoPorHora;
        }

        public void AdicionarVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para estacionar:");
            string? placa = Console.ReadLine();

            if (string.IsNullOrEmpty(placa))
            {
                Console.WriteLine("Placa inválida. Tente novamente.");
                return;
            }
            veiculos.Add(placa);
            Console.WriteLine($"Veículo {placa} adicionado com sucesso!");
            Console.ReadKey();
        }

        public void RemoverVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para remover:");
            string? placa = Console.ReadLine();

            if (string.IsNullOrEmpty(placa))
            {
                Console.WriteLine("Placa inválida. Tente novamente.");
                return;
            }

            if (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine(
                    "Digite a quantidade de horas que o veículo permaneceu estacionado:"
                );
                int horas = Convert.ToInt32(Console.ReadLine());
                decimal valorTotal = PrecoInicial + (PrecoPorHora * horas);
                veiculos.Remove(placa);
                Console.WriteLine(
                    $"O veículo {placa} foi removido e o preço total foi de:{valorTotal:C}"
                );
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine(
                    "Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente."
                );
            }
            Console.ReadKey();
        }

        public void ListarVeiculos()
        {
            if (veiculos.Any())
            {
                Console.WriteLine("Os veículos estacionados são:");
                foreach (var veiculo in veiculos)
                {
                    Console.WriteLine(veiculo);
                }
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.");
                Console.ReadKey();
            }
        }
    }
}

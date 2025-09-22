using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital
{
    internal class Program
    {
        
        
    const int MAX = 15;
        static Paciente[] fila = new Paciente[MAX];
        static int qtdPacientes = 0;

        static void Main(string[] args)
        {
            string opcao;
            do
            {

                Console.WriteLine("MENU");
                Console.WriteLine("1 - Cadastrar paciente");
                Console.WriteLine("2 - Listar pacientes");
                Console.WriteLine("3 - Atender pacientes");
                Console.WriteLine("4 - Alterar dados do cliente");
                Console.WriteLine("q - Sair");
                Console.WriteLine("Escolha uma opção: ");
                opcao = Console.ReadLine();





                switch (opcao)
                {

                    case "1": CadastrarPaciente(); break;
                    case "2": ListarPacientes(); break;
                    case "3": AtenderPacientes(); break;
                    case "4": AlterarDados(); break;
                    case "q": Console.WriteLine("saindo..."); break;
                    default: Console.WriteLine("Opção inválida\n"); break;
                }
            }
        while (opcao != "q");
            }
static void CadastrarPaciente()
        {
            if (qtdPacientes >= MAX)
            {
                Console.WriteLine("Fila cheia! Não é possível cadastrar mais pacientes.\n");
                return;
            }
            Console.Write("Nome do paciente: ");
            string nome = Console.ReadLine();

            Console.Write("Idade do paciente: ");
            int idade = int.Parse(Console.ReadLine());

            Console.Write("Paciente preferencial? (s/n): ");
            bool preferencial = Console.ReadLine().ToLower() == "s";

            Paciente novoPaciente = new Paciente
            {
                nome = nome,
                idade = idade,
                preferencial = preferencial


            };
            if (preferencial)
            {
                // Desloca todos para a direita
                for (int i = qtdPacientes; i > 0; i--)
                {
                    fila[i] = fila[i - 1];
                }
                fila[0] = novoPaciente;
            }
            else
            {
                fila[qtdPacientes] = novoPaciente;
            }
            qtdPacientes++;
            Console.WriteLine("Paciente cadastrado com sucesso!\n");
        }

        static void ListarPacientes()
        {
            if (qtdPacientes == 0)
            {
                Console.WriteLine("Fila vazia.\n");
                return;
            }

            Console.WriteLine("\n--- Lista de pacientes ---");
            for (int i = 0; i < qtdPacientes; i++)
            {
                string pref = fila[i].preferencial ? " (Preferencial)" : "";
                Console.WriteLine($"{i + 1}. {fila[i].nome} - {fila[i].idade} anos{pref}");
            }
            Console.WriteLine();
        }

        static void AtenderPacientes()
        {
            if (qtdPacientes == 0)
            {
                Console.WriteLine("Nenhum paciente na fila.\n");
                return;
            }

            Paciente atendido = fila[0];
            Console.WriteLine($"Paciente {atendido.nome} foi atendido.\n");

            // Desloca a fila
            for (int i = 0; i < qtdPacientes - 1; i++)
            {
                fila[i] = fila[i + 1];
            }
            fila[qtdPacientes - 1] = null;
            qtdPacientes--;
        }

        static void AlterarDados()
        {
            ListarPacientes();
            if (qtdPacientes == 0) return;

            Console.Write("Digite o número do paciente para alterar: ");
            int pos = int.Parse(Console.ReadLine()) - 1;

            if (pos < 0 || pos >= qtdPacientes)
            {
                Console.WriteLine("Posição inválida.\n");
                return;
            }

            Console.Write("Novo nome: ");
            string nome = Console.ReadLine();

            Console.Write("Nova idade: ");
            int idade = int.Parse(Console.ReadLine());

            Console.Write("Preferencial? (s/n): ");
            bool preferencial = Console.ReadLine().ToLower() == "s";

            fila[pos].nome = nome;
            fila[pos].idade = idade;
            fila[pos].preferencial = preferencial;

            Console.WriteLine("Dados alterados com sucesso!\n");
        }
    }
















}



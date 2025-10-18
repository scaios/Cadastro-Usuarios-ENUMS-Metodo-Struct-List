using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cadastro_usuarios
{
    internal class Program
    {

        public struct DadosCadastro_Struct
        {
            public string Nome;
            public UInt32 Idade;
            public string Email;
            public string Telefone;
            public DateTime DataDeNascimento;
            public string NomeDaRua;
            public UInt32 NumeroDaCasa;
        }

        public enum Resultado_e
        {
            Sucesso = 0,
            Sair = 1,
            Excecao = 2
        }

        public static void MostraMensagem(string mensagem)
        {
            Console.WriteLine(mensagem);
            Console.WriteLine("Pressione qualquer tecla para continuar");
            Console.ReadKey();
            Console.Clear();
        }
        public static Resultado_e PegaString(ref string minhaString, string mensagem)
        {
            Resultado_e retorno;
            Console.WriteLine(mensagem);
            string temp = Console.ReadLine();
            if(temp == "s" || temp == "S")
            {
                retorno = Resultado_e.Sair;
            }
            else
            {
                minhaString = temp;
                retorno = Resultado_e.Sucesso;
            }
            Console.Clear();
            return retorno;
        }

        public static Resultado_e PegaData(ref DateTime data, string mensagem)
        {
            Resultado_e retorno;
            do
            {
                try
                {
                    Console.WriteLine(mensagem);
                    string temp = Console.ReadLine();
                    if(temp == "s" || temp == "S")
                    {
                        retorno = Resultado_e.Sair;
                    }
                    else
                    {
                        data = Convert.ToDateTime(temp);
                        retorno = Resultado_e.Sucesso;
                    }
                }
                catch(Exception e)
                {
                    Console.WriteLine("EXCEÇÃO: " + e.Message);
                    Console.WriteLine("Pressione qualquer tecla para continuar");
                    Console.ReadKey();
                    Console.Clear();
                    retorno = Resultado_e.Excecao;
                }


            } while (retorno == Resultado_e.Excecao);
            Console.Clear();
            return retorno;
        }

        public static Resultado_e PegaUint32(ref UInt32 numeroUInt32, string mensagem)
        {
            Resultado_e retorno;
            do
            {
                try
                {
                    Console.WriteLine(mensagem);
                    string temp = Console.ReadLine();
                    if (temp == "s" || temp == "S")
                    {
                        retorno = Resultado_e.Sair;
                    }
                    else
                    {
                        numeroUInt32 = Convert.ToUInt32(temp);
                        retorno = Resultado_e.Sucesso;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("EXCEÇÃO: " + e.Message);
                    Console.WriteLine("Pressione qualquer tecla para continuar");
                    Console.ReadKey();
                    Console.Clear();
                    retorno = Resultado_e.Excecao;
                }


            } while (retorno == Resultado_e.Excecao);
            Console.Clear();
            return retorno;
        }

        public static void CadastraUsuario(ref List<DadosCadastro_Struct> listaDeUsuarios)
        {
            DadosCadastro_Struct cadastroUsuario;
            cadastroUsuario.Nome = "";
            cadastroUsuario.Idade = 0;
            cadastroUsuario.Email = "";
            cadastroUsuario.Telefone = "";
            cadastroUsuario.DataDeNascimento = new DateTime();
            cadastroUsuario.NomeDaRua = "";
            cadastroUsuario.NumeroDaCasa = 0;
            if (PegaString(ref cadastroUsuario.Nome, "Digite o nome completo ou digite S para sair") != Resultado_e.Sucesso)
                return;
            if(PegaData(ref cadastroUsuario.DataDeNascimento, "Digite a data de nascimento no formato DD/MM/AAAA ou digite S para sair") != Resultado_e.Sucesso)
                return;
            if (PegaUint32(ref cadastroUsuario.Idade, "Digite a idade ou digite S para sair") != Resultado_e.Sucesso)
                return;
            if (PegaString(ref cadastroUsuario.Email, "Digite o email ou digite S para sair") != Resultado_e.Sucesso)
                return;
            if (PegaString(ref cadastroUsuario.Telefone, "Digite o telefone ou digite S para sair") != Resultado_e.Sucesso)
                return;
            if (PegaUint32(ref cadastroUsuario.NumeroDaCasa, "Digite o numero da casa ou digite S para sair") != Resultado_e.Sucesso)
                return;
            if(PegaString(ref cadastroUsuario.NomeDaRua, "Digite o nome da rua ou digite S para sair") != Resultado_e.Sucesso)
                return;
            listaDeUsuarios.Add(cadastroUsuario);

        }

        static void Main(string[] args)
        {

            List<DadosCadastro_Struct> listaDeUsuarios = new List<DadosCadastro_Struct>();
            string opcao = "";
            do
            {
                Console.WriteLine("Digite C para cadastrar um novo usuario ou S para sair");
                opcao = Console.ReadKey(true).KeyChar.ToString().ToLower();
                if(opcao == "c")
                {
                    CadastraUsuario(ref listaDeUsuarios);
                }
                else if(opcao == "s")
                {
                    MostraMensagem("Encerrando Programa");
                }
                else
                {
                    MostraMensagem("Opcao desconhecida");
                }
            } while(opcao != "s");

        }
    }
}

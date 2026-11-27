
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Security.Authentication.ExtendedProtection;

namespace EXAMEN4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var reglas = new List<(string Id, int Prio, string[] Ant, string[] Cons)>
            {
                ("R1",65, new[]{"TARJETA_VALIDA","HUELLA_COINCIDE"}, new[]{"IDENTIDAD_CONFIRMADA"}),
                ("R2",80, new[]{"IDENTIDAD_CONFIRMADA","HORARIO_LABORAL" },new[]{"ACCESO_CONCEDIDO" }),
                ("R3",90, new[]{"ACCESO_CONCEDIDO" },new[]{"REGISTRAR_BITACORA" }),
                ("R4",85, new[]{"IDENTIDAD_CONFIRMADA","-HORARIO_LABORAL","-ACOMPANANTE_AUTORIZADO" },new[]{"DENEGAR_Y_BLOQUEAR" }),
            };

            var casos = new[]
            {
                new[]{"TARJETA_VALIDA","HUELLA_COINCIDE","HORARIO_LABORAL"},
                new[]{"TARJETA_VALIDA","HUELLA_COINCIDE",},
                new[]{"TARJETA_VALIDA","HORARIO_LABORAL"},
            };

            for (int i = 0; i < casos.Length; i++)
            {
                Console.WriteLine($"\n=== CASOS{i + 1}{{{string.Join(",", (casos[i]))}}}");
                var hechos= new HashSet<string>(casos[i]);
                var dispersadas = new HashSet<string>();
                var paso = 1;


                while (true)
                {
                    var candidatas = reglas
                        .Where(r => !dispersadas.Contains(r.Id) && r.Ant.All(cond =>
                            cond.StartsWith("-") ? !hechos.Contains(cond.Substring(1)) : hechos.Contains(cond)))
                        .OrderByDescending(r => r.Prio)
                        .FirstOrDefault();

                    if (candidatas.Id == null)
                    {
                        Console.WriteLine($"[PASO{paso}] Punto fijo alcanzado");
                        break;
                    }

                    dispersadas.Add(candidatas.Id);
                    foreach (var c in candidatas.Cons) hechos.Add(c);

                    Console.WriteLine($"[Paso{paso++}disparadas{candidatas.Id} (P:{candidatas.Prio} -> deduce: {{ {string.Join(",", candidatas.Cons)}}}");

                }
                Console.WriteLine($"Hechos Finales:{{{string.Join(",", hechos)}}}");
            }
            

        }
    }  
}

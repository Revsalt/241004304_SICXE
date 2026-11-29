using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\mrrev\source\repos\241004304_SICXE\test\basic_sicxe_test.asm";
            string[] lines = File.ReadAllLines(path);
            List<AssemblyLine> assemblyLines = new List<AssemblyLine>();

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(
                (char[])null,
                StringSplitOptions.RemoveEmptyEntries
                );

                if (parts.Length == 0)
                    continue;

                AssemblyLine tempAL = new AssemblyLine();
                tempAL.LineNumber = i + 1;
                tempAL.OriginalText = lines[i];

                if (parts[0].StartsWith("."))
                {
                    tempAL.Comment = lines[i].Trim();
                    assemblyLines.Add(tempAL);
                    continue;
                }

                int index = 0;

                if (!OpCodeTable.isValidOpCode(parts[0]) && !OpCodeTable.isDirective(parts[0]))
                {
                    tempAL.Label = parts[0];
                    index++;
                }

                if (index < parts.Length)
                {
                    tempAL.Operation = parts[index];
                    index++;
                }

                if (index < parts.Length && tempAL.Operation != "RSUB")
                {
                    tempAL.Operand = parts[index];
                    index++;
                }

                for (int j = index; j < parts.Length; j++)
                {
                    tempAL.Comment += parts[j] + " ";
                }

                if (tempAL.Operation != null &&
                    !OpCodeTable.isValidOpCode(tempAL.Operation) &&
                    !OpCodeTable.isDirective(tempAL.Operation))
                {
                    Console.WriteLine($"Error on line {tempAL.LineNumber}: unknown operation {tempAL.Operation}");
                }

                assemblyLines.Add(tempAL);
            }

            int locctr = 0;

            foreach (AssemblyLine al in assemblyLines)
            {
                if (al.Operation == null)
                    continue;

                if (al.Operation == "START")
                {
                    locctr = Convert.ToInt32(al.Operand, 16);
                    al.Address = locctr;
                    continue;
                }

                al.Address = locctr;

                if (al.Operation == "WORD")
                {
                    locctr += 3;
                }
                else if (al.Operation == "RESW")
                {
                    locctr += 3 * int.Parse(al.Operand);
                }
                else if (al.Operation == "RESB")
                {
                    locctr += int.Parse(al.Operand);
                }
                else if (al.Operation == "BYTE")
                {
                    string text = al.Operand.Substring(2, al.Operand.Length - 3);
                    if (al.Operand[0] == 'C')
                        locctr += text.Length;
                    else
                        locctr += text.Length / 2;
                }
                else if (OpCodeTable.isDirective(al.Operation))
                {

                }
                else if (al.Operation.StartsWith("+"))
                {
                    locctr += 4;
                }
                else if (OpCodeTable.format2.Contains(al.Operation))
                {
                    locctr += 2;
                }
                else if (OpCodeTable.format1.Contains(al.Operation))
                {
                    locctr += 1;
                }
                else
                {
                    locctr += 3;
                }
            }

            Console.WriteLine("Line\tAddr\tLabel\tOp\tOperand");
            foreach (AssemblyLine al in assemblyLines)
            {
                string addr = "";
                if (al.Address != null)
                    addr = al.Address.Value.ToString("X4");

                Console.WriteLine($"{al.LineNumber}\t{addr}\t{al.Label}\t{al.Operation}\t{al.Operand}");
            }
        }
    }
}
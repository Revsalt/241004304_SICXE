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
        static Dictionary<string, int> SYMTAB = new Dictionary<string, int>();

        static List<Literal> LITTAB = new List<Literal>();

        static List<SymbolReference> references = new List<SymbolReference>();

        static List<string> errors = new List<string>();

        static int startAddress = 0;
        static int programLength = 0;

        static void Main(string[] args)
        {
            string path = @"C:\Users\mrrev\source\repos\241004304_SICXE\test\basic_sicxe_test.asm";
            string[] lines = File.ReadAllLines(path);

            List<AssemblyLine> assemblyLines = ParseLines(lines);
            List<AssemblyLine> pass1Lines = Pass1(assemblyLines);

            PrintResults(pass1Lines);
        }

        static List<AssemblyLine> ParseLines(string[] lines)
        {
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

                if (index < parts.Length && tempAL.Operation != "RSUB" && tempAL.Operation != "LTORG"
                    && !OpCodeTable.format1.Contains(tempAL.Operation))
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
                    errors.Add($"Line {tempAL.LineNumber}: unknown operation {tempAL.Operation}");
                }

                assemblyLines.Add(tempAL);
            }

            return assemblyLines;
        }

        static List<AssemblyLine> Pass1(List<AssemblyLine> input)
        {
            List<AssemblyLine> output = new List<AssemblyLine>();
            int locctr = 0;
            bool foundEnd = false;

            foreach (AssemblyLine al in input)
            {
                output.Add(al);

                if (al.Operation == null && al.Label == null)
                    continue;

                if (foundEnd)
                {
                    errors.Add($"Line {al.LineNumber}: code after END");
                    continue;
                }

                if (al.Operation == "START")
                {
                    try
                    {
                        startAddress = Convert.ToInt32(al.Operand, 16);
                    }
                    catch
                    {
                        errors.Add($"Line {al.LineNumber}: bad START address");
                    }
                    locctr = startAddress;
                    al.Address = locctr;
                    continue;
                }

                al.Address = locctr;

                if (al.Label != null)
                {
                    if (SYMTAB.ContainsKey(al.Label))
                        errors.Add($"Line {al.LineNumber}: duplicate label {al.Label}");
                    else
                        SYMTAB.Add(al.Label, locctr);
                }

                if (al.Operation == null)
                    continue;

                if (al.Operand != null && al.Operand.StartsWith("="))
                {
                    AddLiteral(al);
                }
                else
                {
                    string symbol = GetSymbol(al);
                    if (symbol != null)
                    {
                        SymbolReference r = new SymbolReference();
                        r.Symbol = symbol;
                        r.LineNumber = al.LineNumber;
                        r.IsForward = !SYMTAB.ContainsKey(symbol);
                        references.Add(r);
                    }
                }

                if (al.Operation == "END")
                {
                    foundEnd = true;
                    PlaceLiterals(output, ref locctr);
                    programLength = locctr - startAddress;
                }
                else if (al.Operation == "LTORG")
                {
                    PlaceLiterals(output, ref locctr);
                }
                else if (al.Operation == "BASE")
                {
                }
                else if (al.Operation == "WORD")
                {
                    locctr += 3;
                }
                else if (al.Operation == "RESW")
                {
                    int n;
                    if (int.TryParse(al.Operand, out n))
                        locctr += 3 * n;
                    else
                        errors.Add($"Line {al.LineNumber}: bad RESW operand");
                }
                else if (al.Operation == "RESB")
                {
                    int n;
                    if (int.TryParse(al.Operand, out n))
                        locctr += n;
                    else
                        errors.Add($"Line {al.LineNumber}: bad RESB operand");
                }
                else if (al.Operation == "BYTE")
                {
                    int len = GetByteLength(al.Operand);
                    if (len < 0)
                        errors.Add($"Line {al.LineNumber}: bad BYTE operand");
                    else
                        locctr += len;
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
                else if (OpCodeTable.isValidOpCode(al.Operation))
                {
                    locctr += 3;
                }
            }

            if (!foundEnd)
            {
                errors.Add("No END directive");
                programLength = locctr - startAddress;
            }

            foreach (SymbolReference r in references)
            {
                if (!SYMTAB.ContainsKey(r.Symbol))
                    errors.Add($"Line {r.LineNumber}: undefined symbol {r.Symbol}");
            }

            return output;
        }

        static string GetSymbol(AssemblyLine al)
        {
            if (al.Operand == null)
                return null;

            string op = al.Operation.TrimStart('+');

            bool canHaveSymbol = false;
            if (OpCodeTable.isValidOpCode(al.Operation) && !OpCodeTable.format1.Contains(op) && !OpCodeTable.format2.Contains(op))
                canHaveSymbol = true;
            if (al.Operation == "WORD" || al.Operation == "END" || al.Operation == "BASE")
                canHaveSymbol = true;

            if (!canHaveSymbol)
                return null;

            string operand = al.Operand;

            if (operand.StartsWith("#") || operand.StartsWith("@"))
                operand = operand.Substring(1);

            if (operand.EndsWith(",X"))
                operand = operand.Substring(0, operand.Length - 2);

            if (operand.Length > 0 && char.IsLetter(operand[0]))
                return operand;

            return null;
        }

        static int GetByteLength(string operand)
        {
            if (operand == null || operand.Length < 4)
                return -1;

            if (operand[1] != '\'' || operand[operand.Length - 1] != '\'')
                return -1;

            string text = operand.Substring(2, operand.Length - 3);

            if (operand[0] == 'C')
                return text.Length;

            if (operand[0] == 'X' && text.Length % 2 == 0)
                return text.Length / 2;

            return -1;
        }

        static void AddLiteral(AssemblyLine al)
        {
            string name = al.Operand;

            foreach (Literal l in LITTAB)
            {
                if (l.Name == name)
                    return;
            }

            Literal lit = new Literal();
            lit.Name = name;
            lit.Value = name.Substring(1);
            lit.Length = GetByteLength(lit.Value);

            if (lit.Length < 0)
            {
                errors.Add($"Line {al.LineNumber}: bad literal {name}");
                return;
            }

            LITTAB.Add(lit);
        }

        static void PlaceLiterals(List<AssemblyLine> output, ref int locctr)
        {
            foreach (Literal lit in LITTAB)
            {
                if (lit.Address != null)
                    continue;

                lit.Address = locctr;

                AssemblyLine litLine = new AssemblyLine();
                litLine.Operation = "*";
                litLine.Operand = lit.Name;
                litLine.Address = locctr;
                output.Add(litLine);

                locctr += lit.Length;
            }
        }

        static void PrintResults(List<AssemblyLine> lines)
        {
            Console.WriteLine("Line\tAddr\tLabel\tOp\tOperand");
            foreach (AssemblyLine al in lines)
            {
                string addr = "";
                if (al.Address != null)
                    addr = al.Address.Value.ToString("X4");

                string num = "";
                if (al.LineNumber != 0)
                    num = al.LineNumber.ToString();

                Console.WriteLine($"{num}\t{addr}\t{al.Label}\t{al.Operation}\t{al.Operand}");
            }

            Console.WriteLine();
            Console.WriteLine("SYMTAB");
            foreach (KeyValuePair<string, int> s in SYMTAB)
            {
                Console.WriteLine($"{s.Key}\t{s.Value:X4}");
            }

            Console.WriteLine();
            Console.WriteLine("LITTAB");
            foreach (Literal l in LITTAB)
            {
                Console.WriteLine($"{l.Name}\t{l.Length}\t{l.Address:X4}");
            }

            Console.WriteLine();
            Console.WriteLine("Forward references");
            foreach (SymbolReference r in references)
            {
                if (r.IsForward && SYMTAB.ContainsKey(r.Symbol))
                    Console.WriteLine($"Line {r.LineNumber}: {r.Symbol} -> {SYMTAB[r.Symbol]:X4}");
            }

            Console.WriteLine();

            if (errors.Count > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Errors");
                foreach (string e in errors)
                    Console.WriteLine(e);
            }
        }
    }
}
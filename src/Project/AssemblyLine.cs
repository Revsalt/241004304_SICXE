using System;
using System.Collections.Generic;
using System.Linq;

namespace Project
{
    public class AssemblyLine
    {
        public int LineNumber { get; set; }
        public string OriginalText { get; set; }
        public string Label { get; set; }
        public string Operation { get; set; }
        public string Operand { get; set; }
        public string Comment { get; set; }
        public int? Address { get; set; }
        public string ObjectCode { get; set; }
    }

    public class Literal
    {
        public string Name { get; set; }   
        public string Value { get; set; }  
        public int Length { get; set; }   
        public int? Address { get; set; }   
    }

    public class SymbolReference
    {
        public string Symbol { get; set; }
        public int LineNumber { get; set; }
        public bool IsForward { get; set; }
    }

    public static class OpCodeTable
    {
        public static Dictionary<string, string> opCodes = new Dictionary<string, string>
        {
            // format 1
            { "FIX", "C4" }, { "FLOAT", "C0" }, { "HIO", "F4" },
            { "NORM", "C8" }, { "SIO", "F0" }, { "TIO", "F8" },

            // format 2
            { "CLEAR", "B4" }, { "TIXR", "B8" },
            { "ADDR", "90" }, { "COMPR", "A0" }, { "DIVR", "9C" },
            { "MULR", "98" }, { "RMO", "AC" }, { "SUBR", "94" },
            { "SHIFTL", "A4" }, { "SHIFTR", "A8" },
            { "SVC", "B0" },

            // format 3/4
            { "ADD", "18" }, { "ADDF", "58" }, { "AND", "40" }, { "COMP", "28" },
            { "COMPF", "88" }, { "DIV", "24" }, { "DIVF", "64" }, { "J", "3C" },
            { "JEQ", "30" }, { "JGT", "34" }, { "JLT", "38" }, { "JSUB", "48" },

            { "LDA", "00" }, { "LDB", "68" }, { "LDCH", "50" }, { "LDF", "70" },
            { "LDL", "08" }, { "LDS", "6C" }, { "LDT", "74" }, { "LDX", "04" },
            { "LPS", "D0" }, { "MUL", "20" }, { "MULF", "60" }, { "OR", "44" },
            { "RD", "D8" },

            { "SSK", "EC" }, { "STA", "0C" }, { "STB", "78" }, { "STCH", "54" },
            { "STF", "80" }, { "STI", "D4" }, { "STL", "14" }, { "STS", "7C" },
            { "STSW", "E8" }, { "STT", "84" }, { "STX", "10" }, { "SUB", "1C" },
            { "SUBF", "5C" }, { "TD", "E0" }, { "TIX", "2C" }, { "WD", "DC" },

            { "RSUB", "4C" }
        };

        public static string[] format1 = new string[]
        {
            "FIX","FLOAT","HIO","NORM","SIO","TIO"
        };

        public static string[] format2 = new string[]
        {
            "CLEAR","TIXR","ADDR","COMPR","DIVR","MULR","RMO","SUBR","SHIFTL","SHIFTR","SVC"
        };


        public static Dictionary<string, int> registers = new Dictionary<string, int>
        {
            { "A", 0 }, { "X", 1 }, { "L", 2 }, { "B", 3 }, { "S", 4 },
            { "T", 5 }, { "F", 6 }, { "PC", 8 }, { "SW", 9 }
        };

        public static string[] directives = new string[]
        {
            "START","END","BYTE","WORD","RESB","RESW","BASE","LTORG"
        };

        public static bool isValidOpCode(string value)
        {
            if (value.StartsWith("+"))
            {
                value = value.Substring(1);
                if (format1.Contains(value) || format2.Contains(value))
                    return false;
            }

            return opCodes.ContainsKey(value);
        }

        public static bool isDirective(string value)
        {
            return directives.Contains(value);
        }
    }
}
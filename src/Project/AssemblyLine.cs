using System;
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

    public static class OpCodeTable
    {
        // instructions (format 3, or format 4 if it starts with +)
        public static string[] opCodes = new string[]
        {
            "LDA","LDB","LDX","LDL","LDCH","STA","STB","STX","STL","STCH",
            "ADD","SUB","MUL","DIV","COMP","TIX",
            "J","JEQ","JLT","JGT","JSUB","RSUB"
        };

        // format 2 instructions (2 bytes)
        public static string[] format2 = new string[]
        {
            "CLEAR","COMPR","ADDR","SUBR","MULR","DIVR","RMO","TIXR"
        };

        // format 1 instructions (1 byte)
        public static string[] format1 = new string[]
        {
            "FIX","FLOAT","NORM"
        };

        public static string[] directives = new string[]
        {
            "START","END","BYTE","WORD","RESB","RESW","BASE"
        };

        public static bool isValidOpCode(string value)
        {
            // format 4 like +JSUB
            if (value.StartsWith("+"))
                value = value.Substring(1);

            if (opCodes.Contains(value) || format2.Contains(value) || format1.Contains(value))
                return true;

            return false;
        }

        public static bool isDirective(string value)
        {
            return directives.Contains(value);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace NumoOS
{
    public class NumoAssembler
    {
        private static int ParseReg(string regStr)
        {
            regStr = regStr.Trim().ToUpper();
            if (regStr.Length != 2)
            {
                throw new Exception($"Invalid Register: {regStr}");
            }
            char prefix = regStr[0];
            char digit = regStr[1];
            if ((prefix != 'R' && prefix != 'W') || digit < '0' || digit > '7')
            {
                throw new Exception($"Invalid register: {regStr}");
            }
            int num = digit - '0';
            return prefix == 'W' ? (num | 0x8) : num;
        }
        private static byte ParseByte(string valStr)
        {
            valStr = valStr.Trim().ToUpper();
            if (valStr.StartsWith("0X"))
            {
                return Convert.ToByte(valStr, 16);
            }
            else
            {
                return byte.Parse(valStr);
            }
        }
        public static List<ushort>? ParseLine(string line)
        {
            string clean = line.Trim();
            if (string.IsNullOrEmpty(clean) || line.StartsWith("^^") || clean.StartsWith("#"))
            {
                return null;
            }
            var result = new List<ushort>();
            if (clean.ToUpper().StartsWith("OUTPUT "))
            {
                string arg = clean.Substring(6).Trim();
                if (arg.StartsWith("\"") && arg.EndsWith("\"") && arg.Length >= 2)
                {
                    string text = arg.Substring(1, arg.Length - 2);
                    foreach (char ch in text)
                    {
                        result.Add((ushort)((0xE << 12) | (byte)ch));
                    }
                    return result;
                }
                else
                {
                    int reg = ParseReg(arg);
                    result.Add((ushort)((0x6 << 12) | (reg << 8)));
                    return result;
                }
            }
            string[] parts = clean.ToUpper().Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            string cmd = parts[0];

            switch (cmd)
            {
                case "LOAD":
                    if (parts.Length < 3) throw new Exception("LOAD requires register and value");
                    result.Add((ushort)((0x1 << 12) | (ParseReg(parts[1]) << 8) | ParseByte(parts[2])));
                    break;

                case "ADD":
                case "SUB":
                case "MUL":
                case "XCHG":
                case "STORE":
                case "FETCH":
                case "CMP":
                    if (parts.Length < 3) throw new Exception($"{cmd} requires 2 registers");
                    int op = cmd == "ADD" ? 0x2 :
                             cmd == "SUB" ? 0x3 :
                             cmd == "MUL" ? 0xA :
                             cmd == "XCHG" ? 0x4 :
                             cmd == "STORE" ? 0x7 :
                             cmd == "FETCH" ? 0x8 : 0xB;
                    result.Add((ushort)((op << 12) | (ParseReg(parts[1]) << 8) | ParseReg(parts[2])));
                    break;

                case "OUT":
                case "IN":
                    if (parts.Length < 2) throw new Exception($"{cmd} requires 1 register");
                    int ioOp = cmd == "OUT" ? 0x5 : 0x9;
                    result.Add((ushort)((ioOp << 12) | (ParseReg(parts[1]) << 8)));
                    break;

                case "JMP":
                case "JE":
                case "JNE":
                    if (parts.Length < 2) throw new Exception($"{cmd} requires address");
                    int jmpOp = cmd == "JMP" ? 0xC : cmd == "JE" ? 0xD : 0x0;
                    result.Add((ushort)((jmpOp << 12) | ParseByte(parts[1])));
                    break;

                case "HALT":
                    result.Add(0xF000);
                    break;
                default: 
                    throw new Exception($"Unknown command: {cmd}");
                    
            }
            return result;
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Text;


// NumoCore.cs is not the main core of kernel!!!
// this is for NumoAssembler.cs!!!!!!!


namespace NumoOS
{
    public class NumoCore
    {
        // Regs:
        public ushort[] Regs = new ushort[8]; //R0-R7
        public ushort[] WRegs = new ushort[8]; //W0-W7
        
        // SysRegs:
        public ushort[] SysRegs = new ushort[6]; //S0-S5

        // Memory:
        public byte[] Memory = new byte[65536]; //64KB of virtual ram

        public ushort PC = 0;
        public bool ZeroFlag = false;
        public bool Running = true;

        public string Output = "";

        public ushort GetReg(int code) 
        {
            if ((code & 0x8) != 0) {
                return WRegs[code & 0x7];
            }
            else
            {
                return Regs[code & 0x7];
            }
        }

        public void SetReg(int code, ushort value)
        {

            if ((code & 0x8) != 0)
            {
                WRegs[code & 0x7] = value;
            }
            else
            {
                Regs[code & 0x7] = value;
            }
        }

        public ushort ReadWord(ushort addr)
        {
            int highByte = Memory[addr] << 8;
            int lowByte = Memory[(ushort)(addr + 1)];
            return (ushort)(highByte | lowByte);
        }
        public void WriteWord(ushort addr, ushort value)
        {
            Memory[addr] = (byte)(value >> 8);
            Memory[(ushort)(addr + 1)] = (byte)(value & 0xFF);
        }
        public void Step()
        {
            //FETCH
            ushort instr = ReadWord(PC);
            PC += 2;

            //DECODE
            int opcode = (instr >> 12) & 0xF;
            int reg1 = (instr >> 8) & 0xF;
            int reg2 = instr & 0xF;
            byte imm8 = (byte)(instr & 0xFF);

            //EXECUTE
            switch (opcode)
            {
                //DEFAULT COMMANDS
                case 0x1: // LOAD
                    SetReg(reg1, imm8);
                    break;

                //ARICHMETIC
                case 0x2: //ADD
                    SetReg(reg1, (ushort)(GetReg(reg1) + GetReg(reg2)));
                    break;
                case 0x3: //SUB
                    SetReg(reg1, (ushort)(GetReg(reg1) - GetReg(reg2)));
                    break;
                case 0xA: //MUL
                    SetReg(reg1, (ushort)(GetReg(reg1) * GetReg(reg2)));
                    break;
                case 0x4: //XCHG
                    ushort val1 = GetReg(reg1);
                    ushort val2 = GetReg(reg2);
                    SetReg(reg1, val2);
                    SetReg(reg2, val1);
                    break;

                // MEMORY OPERATIONS
                case 0x7: //STORE
                    WriteWord(GetReg(reg2), GetReg(reg1));
                    break;
                case 0x8: //FETCH
                    SetReg(reg1, ReadWord(GetReg(reg2)));
                    break;

                // COMPARISONS AND TRANSITIONS
                case 0xB:
                    ZeroFlag = (GetReg(reg1) == GetReg(reg2));
                    break;
                case 0xC:
                    PC = imm8;
                    break;
                case 0xD:
                    if (ZeroFlag)
                    {
                        PC = imm8;
                    }
                    break;
                case 0x0:
                    if (!ZeroFlag) 
                    {
                        PC = imm8;
                    }
                    break;

                // INPUT AND OUTPUT
                case 0x5:
                    Output += (char)(GetReg(reg1) & 0xFF);
                    break;
                case 0x6:
                    Output += GetReg(reg1).ToString();
                    break;
                case 0xE:
                    Output += (char)imm8;
                    break;
                case 0x9:
                    string? line = Console.ReadLine();
                    if (!string.IsNullOrEmpty(line))
                    {
                        SetReg(reg1, (ushort)line[0]);
                    }
                    else
                    {
                        SetReg(reg1, 0);
                    }
                    break;
                case 0xF:
                    Running = false;
                    break;
                
            }
        }
        public void Run()
        {
            int cycles = 0;
            const int maxCycles = 10000;

            int steps = 0;
            while (Running && steps < 100000)
            {
                Step();
                steps++;
                cycles++;
                if (cycles > maxCycles)
                {
                    Running = false;
                    Output += "\n[CPU Halt: Cycle limit exceeded (missing HALT?)]";
                    break;
                }

            }

            if (steps >= 100000)
            {
                Console.WriteLine("\n[NumoAssembly Error]: Infinite loop detected (100.000 steps limit)");
                Running = false;
            }
        }
    }
}

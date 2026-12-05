using Archipelago.Core.Util;
using DSAP.Models;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DSAP.Helpers
{
    public class HookHelper
    {
        internal class Hook
        {
            internal ulong Loc_start;
            internal int ReplacedLength;
            internal byte[] Bytes;
            internal byte[] Jmpstub;
            public Hook(ulong loc_start, int replaced_length, byte[] bytes, byte[] jmpstub)
            {
                Loc_start = loc_start;
                ReplacedLength = replaced_length;
                Bytes = bytes;
                Jmpstub = jmpstub;
            }
        }
        internal static List<Hook> HookList = new List<Hook>();
        // creates a hook at loc_start
        // replaces loc_Start with a jmp to the given new_instructions array of bytes
        // Adds replaced_length bytes of instructions from loc_start before the new_instructions, and a jmp back.
        //  -> This means that the first jmp's code only will be actually processed, because a 2nd inserted jmp would simply jmp to the first one, which returns to the original position
        internal static void AddHook(ulong loc_start, int replaced_length, byte[] new_instructions, bool include_replaced_bytes)
        {
            byte[] replaced_instructions = Memory.ReadByteArray(loc_start, replaced_length);
            ulong replacement_func_start_addr = (ulong)Memory.Allocate(1000, Memory.PAGE_EXECUTE_READWRITE);

            var jmpstub = new byte[]
            {
                0xff, 0x25, 0x00, 0x00, 0x00, 0x00,       //jmp    QWORD PTR [rip+0x0]        # 6 <_main+0x6>
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, // target address
                // then the address to jump to (8 bytes)
            };
            Array.Copy(BitConverter.GetBytes(replacement_func_start_addr), 0, jmpstub, 6, 8); // target address

            var return_jmp = new byte[]
            {
                0xff, 0x25, 0x00, 0x00, 0x00, 0x00,          // jmp    QWORD PTR [rip+0x8]
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, // jmp's target address
            };



            ulong next_write_pos = replacement_func_start_addr;
            // write the replaced instructions if the bool is on
            if (include_replaced_bytes)
            {
                Memory.WriteByteArray(next_write_pos, replaced_instructions); // write the replaced instructions
                next_write_pos += (ulong)replaced_instructions.Length;
            }

            Memory.WriteByteArray(next_write_pos, new_instructions); // write new instructions into its hook area
            next_write_pos += (ulong)new_instructions.Length;

            Memory.WriteByteArray(next_write_pos, return_jmp); // write the return instruction
            next_write_pos += (ulong)6; // point to return address
            Memory.WriteByteArray(next_write_pos, BitConverter.GetBytes(loc_start + (ulong)replaced_length)); // write the return address

            //Memory.WriteByteArray(replacement_func_start_addr + new_instructions.Length, return_jmp);
            Memory.WriteByteArray(loc_start, jmpstub); // write jmp stub (e.g. "create hook")

            var conflicting_hooks = HookList.Where(x => x.Loc_start == loc_start).ToList();
            foreach (var hook in conflicting_hooks)
            {
                Log.Logger.Warning($"Duplicate hook found in list: addr {hook.Loc_start}");
                HookList.Remove(hook);
                Log.Logger.Information($"Overwriting duplicate hook");
            }
            HookList.Add(new Hook(loc_start, replaced_length, new_instructions, jmpstub));
        }
        internal static void RemoveHook(ulong location, byte[] original_bytes)
        {
            Memory.WriteByteArray(location, original_bytes);
            
            var known_hooks = HookList.Where(x => x.Loc_start == location);
            foreach (var hook in known_hooks)
            {
                HookList.Remove(hook);
            }
        }

        internal static void CheckHooks()
        {
            foreach (Hook hook in HookList)
            {
                if (hook.Loc_start != 0 && hook.ReplacedLength != 0 && hook.Jmpstub.Length > 0)
                {
                    byte[] checkedHookBytes = Memory.ReadByteArray(hook.Loc_start, hook.Jmpstub.Length);
                    if (!checkedHookBytes.SequenceEqual(hook.Jmpstub))
                    {
                        Log.Logger.Error($"Error: Hook was removed by game. Please report these messages to the developer.");
                        Log.Logger.Error($"time <{DateTime.Now.ToLocalTime()}>, addr=<{hook.Loc_start:X}>");
                        Log.Logger.Error($"jmpstub=<{String.Join(",",hook.Jmpstub.Select(x => $"{x:X}"))}> over=<{String.Join(",",checkedHookBytes.Select(x => $"{x:X}"))}>");
                        Log.Logger.Error($"Attempting to reinsert hook.");
                        Memory.WriteByteArray(hook.Loc_start, hook.Jmpstub);
                        byte[] recheckedHookBytes = Memory.ReadByteArray(hook.Loc_start, hook.Jmpstub.Length);
                        if (recheckedHookBytes.SequenceEqual(hook.Jmpstub))
                            Log.Logger.Information($"Hook reinsertion completed.");
                    }
                }
            }
        }
        // hook to prevent items going into inventory
        internal static void AddAPItemHook(long min, long max)
        {
            ulong target_func_start = 0x1407479E0;
            byte[] replaced_instructions = Memory.ReadByteArray(target_func_start, 14);

            //CMP r9d,0x12345678
            //JL OVER
            //CMP r9d,0x12345678
            //JG OVER
            // RET and 5 nops (could be replaced with mov r9d,<value>)
            // OVER (label)
            // 14 nops (replaced with source 14 bytes overwritten by jmp instruction)
            //  jmp        qword[rip+0]
            // <return address>
            var new_instructions = new byte[]
            {
                0x41, 0x81, 0xf8, 0x78, 0x56, 0x34, 0x12,    // cmp r9d,0x12345678
                0x7c, 0x0f,                                  // jl     OVER
                0x41, 0x81, 0xf8, 0x78, 0x56, 0x34, 0x12,    // cmp    r9d,0x12345678
                0x7f, 0x06,                                  // jg     OVER
                0xc3, 0x90, 0x90, 0x90, 0x90, 0x90,          // ret and 5 nops
                //0x41, 0xb8, 0x72, 0x01, 0x00, 0x00,          // mov    r9d,0x172 (dec 370)
                // OVER (label)
                0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90,    // 14 nops -> get replaced with source 14 bytes
                0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90,
            };

            Array.Copy(BitConverter.GetBytes(min), 0, new_instructions, 3, 4); // min
            Array.Copy(BitConverter.GetBytes(max), 0, new_instructions, 12, 4); // max
            Array.Copy(replaced_instructions, 0, new_instructions, 24, 14); // replaced_instructions

            AddHook(target_func_start, 14, new_instructions, false);
        }
        // hook to prevent item popups for "location" items...we popup these explicitly in the LocationCompleted instead
        internal static void AddAPItemPopupHook(long min, long max)
        {
            ulong target_func_start = 0x140728c90;
            byte[] replaced_instructions = Memory.ReadByteArray(target_func_start, 14);

            //CMP r9d,0x12345678
            //JL OVER
            //CMP r9d,0x12345678
            //JG OVER
            // RET and 5 nops (could be replaced with mov r9d,<value>)
            // OVER (label)
            // 14 nops (replaced with source 14 bytes overwritten by jmp instruction)
            //  jmp        qword[rip+0]
            // <return address>
            var new_instructions = new byte[]
            {
                0x41, 0x81, 0xf8, 0x78, 0x56, 0x34, 0x12,    // cmp r9d,0x12345678
                0x7c, 0x0f,                                  // jl     OVER
                0x41, 0x81, 0xf8, 0x78, 0x56, 0x34, 0x12,    // cmp    r9d,0x12345678
                0x7f, 0x06,                                  // jg     OVER
                0xc3, 0x90, 0x90, 0x90, 0x90, 0x90,          // ret and 5 nops
                //0x41, 0xb8, 0x72, 0x01, 0x00, 0x00,          // mov    r9d,0x172 (dec 370)
                // OVER (label)
                0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90,    // 14 nops -> get replaced with source 14 bytes
                0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90,
            };

            Array.Copy(BitConverter.GetBytes(min), 0, new_instructions, 3, 4); // min
            Array.Copy(BitConverter.GetBytes(max), 0, new_instructions, 12, 4); // max
            Array.Copy(replaced_instructions, 0, new_instructions, 24, 14); // replaced_instructions

            AddHook(target_func_start, 14, new_instructions, false);
        }
    }
}

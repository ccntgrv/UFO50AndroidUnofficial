using UndertaleModLib.Models;
using UndertaleModLib.Decompiler;
using UndertaleModLib.Compiler;
using System;
using System.Linq;

foreach (var ext in Data.Extensions)
{
    if (ext.Name?.Content == "Steamworks")
    {
        ext.ClassName = Data.Strings.MakeString("Steamworks");
        Console.WriteLine($"Set Steamworks extension class to {ext.ClassName.Content}");
    }
}

// --- Reduce CPU spin-waiting / battery heat on Android ---
var initScript = Data.Scripts.FirstOrDefault(s => s.Name?.Content == "scrInit")?.Code;
if (initScript != null)
{
    GlobalDecompileContext context = new GlobalDecompileContext(Data);
    string code = new Underanalyzer.Decompiler.DecompileContext(context, initScript, Data.ToolInfo.DecompilerSettings).DecompileToString();

    code += "\ndisplay_set_timing_method(tm_sleep);\ndisplay_set_sleep_margin(1);\n";

    CompileGroup group = new CompileGroup(Data);
    group.QueueCodeReplace(initScript, code);
    group.Compile();
    Console.WriteLine("Injected tm_sleep and sleep_margin=1 into scrInit");
}
else
{
    Console.WriteLine("Warning: scrInit not found");
}

using System;
using System.Linq;
using UndertaleModLib;
using UndertaleModLib.Models;
using UndertaleModLib.Decompiler;
using Underanalyzer.Decompiler;

EnsureDataLoaded();

// Hook into the first persistent manager/controller object's Step event
// so application_surface stays capped even if the game tries to resize it to screen resolution.
var targetCode = Data.Code.FirstOrDefault(c => c.Name?.Content.Contains("gml_Object_") == true 
                                            && c.Name.Content.EndsWith("_Step_0")
                                            && (c.Name.Content.ToLower().Contains("init") 
                                             || c.Name.Content.ToLower().Contains("main") 
                                             || c.Name.Content.ToLower().Contains("system")
                                             || c.Name.Content.ToLower().Contains("display")
                                             || c.Name.Content.ToLower().Contains("game")));

if (targetCode == null)
{
    throw new Exception("Could not find a main Step_0 controller event to inject resolution cap.");
}

GlobalDecompileContext context = new GlobalDecompileContext(Data);
string decompiled = new DecompileContext(context, targetCode, Data.ToolInfo.DecompilerSettings).DecompileToString();

string patch = @"
if (surface_exists(application_surface)) {
    if (surface_get_width(application_surface) > 1280 || surface_get_height(application_surface) > 720) {
        surface_resize(application_surface, 1280, 720);
    }
}
";

UndertaleModLib.Compiler.CodeImportGroup importGroup = new UndertaleModLib.Compiler.CodeImportGroup(Data);
importGroup.QueueReplace(targetCode, decompiled + "\n" + patch);
importGroup.Import();

Console.WriteLine($"Injected 1280x720 application_surface cap into {targetCode.Name.Content}");

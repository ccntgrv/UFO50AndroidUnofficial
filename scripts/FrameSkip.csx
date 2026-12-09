var code = Data.Code.ByName("gml_Object_OBJ_NAME_Step_0");
code.AppendGML(@"
if (!variable_global_exists(""fskip"")) global.fskip = false;
global.fskip = !global.fskip;
draw_enable_drawevent(!global.fskip);
", Data);

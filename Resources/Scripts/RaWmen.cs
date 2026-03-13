using System;
using System.Reflection;
using Godot;
using GC = Godot.Collections;

namespace RaWmen;

public enum CanvasType
{
    MainMenu,
    Settings,
    Game
}

public partial class RaWmen : Node
{
    [Export]
    private PackedScenes _packedScenes;

    public static PackedScenes PackedScenes;
    public static Signals Signals = new Signals();

	public static int DayCount = 0;

    public override void _Ready()
    {
        PackedScenes = _packedScenes;
    }

    public static Variant LoadFile(string fileName, string folderName = "")
	{
		folderName = folderName != "" ? $"{folderName}/" : "";
		string filePath = $"res://JSON/{folderName}{fileName}.json";

		Json json = new Json();

		try
		{
			using FileAccess fileAccess = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
			string jsonString = fileAccess.GetAsText();

			if (json.Parse(jsonString) != Error.Ok) throw new Exception($"Couldn't Parse {fileName}");

			PrintRich.PrintJSONSuccess(fileName);

			return json.Data;
		}
		catch
		{
			string className = MethodBase.GetCurrentMethod().DeclaringType.Name;
			string message = $"Couldn't Parse File - {fileName}";
			string result = "Returning Default/Null";
			PrintRich.PrintError(className, message, result);

			return default;
		}
	}
}

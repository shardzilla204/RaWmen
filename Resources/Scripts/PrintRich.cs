using Godot;
using System.Runtime.CompilerServices;

namespace RaWmen;

public enum TextColor
{
	Red, // In-Game Error
	Orange, // Action
	Yellow, // General Event
	Green, // In-Game Success
	Blue,
	Purple,
   	Brown,
}

public partial class PrintRich : Node
{
   [Export]
   private bool _isConsoleEnabled = true;

   [Export]
   private bool _areFilePathsVisible = false;

   public static bool IsConsoleEnabled;
   public static bool AreFilePathsVisible;

    public override void _EnterTree()
    {
        IsConsoleEnabled = _isConsoleEnabled;
        AreFilePathsVisible = _areFilePathsVisible;
    }

    public static void Print(string text, TextColor textColor = TextColor.Yellow, bool hasLine = false)
    {
        if (!IsConsoleEnabled) return;

        string colorHex = GetColorHex(textColor);
        GD.PrintRich($"[color={colorHex}]{text}[/color]");

        if (!hasLine) return;

        GD.Print(); // Spacing
    }

    // For loading data for objects
    public static void PrintJSONSuccess(string fileName, TextColor textColor = TextColor.Green)
    {
        string successMessage = $"{fileName} Successfully Loaded";
        Print(successMessage, textColor);
    }

    // For player's save files
    public static void PrintFileSuccess(string name, FileAccess file, string state, TextColor textColor = TextColor.Green)
    {
        string successMessage = $"{name} Successfully {state}";
        if (AreFilePathsVisible)
        {
            successMessage += $" At {file.GetPathAbsolute()}";
        }
        Print(successMessage, textColor);
    }

    public static void PrintError(string className, string message, string result = "", [CallerMemberName] string memberName = "", [CallerLineNumber] int lineNumber = 0)
    {
        result = string.IsNullOrEmpty(result) ? "" : $"| {result}";
        string errorMessage = $"{className}.cs | {memberName} (Line {lineNumber}) | {message} {result}";
        GD.PrintErr(errorMessage);
    }

    public static void PrintDialogue(DialogueData dialogueData)
    {
        string id = $"Dialogue ID: {dialogueData.ID}";
        Print(id, hasLine: true);
        foreach (DialogueLineData dialogueLineData in dialogueData.Lines)
        {
            PrintDialogueLines(dialogueLineData);
            GD.Print(); // Spacing
        }
    }

    private static void PrintDialogueLines(DialogueLineData dialogueLineData)
    {
        string id = $"Dialogue Line ID: {dialogueLineData.ID}";
        string speaker = $"Speaker: {dialogueLineData.Speaker}";
        string text = $"Text: {dialogueLineData.Text}";

        Print(id);
        Print(speaker);
        Print(text, hasLine: true);
        Print($"Responses:");
        foreach (DialogueChoiceData dialogueChoiceData in dialogueLineData.Choices)
        {
            PrintDialogueChoice(dialogueChoiceData);
        }
    }

    private static void PrintDialogueChoice(DialogueChoiceData dialogueChoiceData)
    {
        string text = $"\t{dialogueChoiceData.NextID}: {dialogueChoiceData.Text}";
        Print(text);
    }

    public static string GetColorHex(TextColor textColor) => textColor switch
	{
		TextColor.Red => "B80F0A",
		TextColor.Orange => "FC6B02",
		TextColor.Yellow => "E9D66B",
		TextColor.Green => "76CD26",
		TextColor.Blue => "6495ED",
		TextColor.Purple => "CA9BF7",
		TextColor.Brown => "483C32",
		_ => "FFFFFF",
	};
}
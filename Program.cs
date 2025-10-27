using System.Diagnostics;

File.WriteAllText("session.txt", string.Empty);
Console.WriteLine("Press ESC to quit the program");
Console.WriteLine("Start typing:");

while (true)
{
    var keyInfo = Console.ReadKey(intercept: true);
    string keyPressed = keyInfo.Key.ToString();
    if ((keyInfo.Modifiers & ConsoleModifiers.Shift) != 0)
    {
        keyPressed = "sft" + keyPressed;
    }
    if ((keyInfo.Modifiers & ConsoleModifiers.Control) != 0)
    {
        keyPressed = "ctl" + keyPressed;
    }
    if ((keyInfo.Modifiers & ConsoleModifiers.Alt) != 0)
    {
        keyPressed = "alt" + keyPressed;
    }
    Console.Write("*");
    //Console.Write($"{keyPressed} ");
    File.AppendAllText("session.txt", $"{keyPressed} ");
    if (keyInfo.Key == ConsoleKey.Escape)
    {
        Process.Start(new ProcessStartInfo("notepad.exe", "session.txt"));
        break;
    }
}


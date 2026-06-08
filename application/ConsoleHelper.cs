namespace YadgaarEvents
{
    // Retained for backward compatibility with AdminUI console class.
    // WinForms GUI does NOT use this class.
    public static class ConsoleHelper
    {
        public static int StartX = 20;
        public static int StartY = 8;
        public static void GoTo(int x, int y) { }
        public static void PrintBanner()       { }
        public static void PrintBox()          { }
        public static void PrintHeader(string t, int x, int y) { }
        public static void ResetScreen()       { }
        public static void ShowSuccess(string m, int x, int y) { }
        public static void ShowError(string m,   int x, int y) { }
        public static void Wait(int ms = 1500) { System.Threading.Thread.Sleep(ms); }
    }
}

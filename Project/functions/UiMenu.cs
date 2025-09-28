
namespace Project.functions
{
    internal class UiMenu
    {
        public UiMenu() { }

        public static void PrintHelpUi()
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine("1 - Create New Playlist");
            Console.WriteLine("2 - All PlayList");
            Console.WriteLine("3 - Add Music in PlayList");
            Console.WriteLine("4 - Delete PlayList");
            Console.WriteLine("5 - This Ui");
            Console.WriteLine("6 - Read Playlist");
            Console.WriteLine("ESC - Exit app");
            Console.WriteLine("-----------------------------");
        }
        
    }
}

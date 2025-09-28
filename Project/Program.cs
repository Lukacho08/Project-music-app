using Project;
using Project.functions;


FileWorker file = new FileWorker();


Console.WriteLine("Welcome to music app!");
Console.WriteLine();
UiMenu.PrintHelpUi();


bool done = false;

while (!done)
{
    var keyInfo = Console.ReadKey(true);

    switch (keyInfo.Key)
    {
        case ConsoleKey.D1:

            string nameOfPlayList;
                Console.WriteLine();
                Console.WriteLine("Write ESC if you want to stop");
                Console.Write("Enter Name Of New Playlist: ");
                nameOfPlayList = Console.ReadLine();
            if (nameOfPlayList != "ESC")
            {
                file.CreatePlaylist(nameOfPlayList);
            }
            else
            {
                Console.WriteLine("Stopped!");
                Console.WriteLine();
            }
            break;

        case ConsoleKey.D2:
            file.PrintPlaylist();
            break;
        case ConsoleKey.D4:
            string nameOfPlayListToDelete;
            Console.WriteLine();
            Console.WriteLine("Write ESC if you want to stop");
            Console.Write("Enter Name Of Playlist You Want To Delete (dont write .txt): ");
            nameOfPlayListToDelete = Console.ReadLine();
            if (nameOfPlayListToDelete != "ESC")
            {
                file.DeletePlaylist(nameOfPlayListToDelete);
            }
            else
            {
                Console.WriteLine("Stopped!");
                Console.WriteLine();
            }
                break;

        case ConsoleKey.D5:
            UiMenu.PrintHelpUi();
            break;

        case ConsoleKey.D6:
            string nameOfPlayListToRead;
            Console.WriteLine();
            Console.WriteLine("Write ESC if you want to stop");
            Console.Write("Enter Name Of New Playlist: ");
            nameOfPlayListToRead = Console.ReadLine();
            if (nameOfPlayListToRead != "ESC")
            {
                file.ReadPlaylist(nameOfPlayListToRead);
            }

        
            break;

            case ConsoleKey.D3:
            Console.WriteLine();
            Console.Write("write where you want to add your song: ");
            string nameOfPlaylist;
            nameOfPlaylist = Console.ReadLine();
            if (file.checkIfSongExists(nameOfPlaylist))
            {
                Console.Write("Enter name of song you want to enter: ");
                string nameOfSong;
                nameOfSong = Console.ReadLine();
                file.AddToPlaylist(nameOfPlaylist, nameOfSong);
            } else
            {
                Console.WriteLine("playlist does not exists!");
            }
            break;

        case ConsoleKey.Escape:
            done = true;
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Thanks For Visiting");
            break;



    }
}
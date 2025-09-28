using System;
using System.IO;

namespace Project
{
    internal class FileWorker
    {

        string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");


        public void PrintPlaylist()
        {
            if (Directory.Exists(folderPath))
            {
                string[] filesInDirectory = Directory.GetFiles(folderPath);
                if(filesInDirectory.Length != 0)
                {
                int lineCount = 1;
                    Console.WriteLine("---------PlayList---------");
                    Console.WriteLine();
                    foreach (string file in filesInDirectory)
                {

                    Console.Write(lineCount + ": ");
                    Console.WriteLine(file);

                    lineCount++;
                }
                    Console.WriteLine();
                    Console.WriteLine("--------------------------");

                }
                else
                {
                    Console.WriteLine("---------PlayList---------");
                    Console.WriteLine();
                    Console.WriteLine("PlayList Is empty");
                    Console.WriteLine();
                    Console.WriteLine("--------------------------");
                }
            }
            else {
                Console.WriteLine("something went wrong");
            }
        }

        public void CreatePlaylist(string nameOfPlaylist)
        {
            string combinedPath = Path.Combine(folderPath, nameOfPlaylist + ".txt");
            
            string directory = Path.GetDirectoryName(combinedPath);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            if (!File.Exists(combinedPath))
            {
                File.Create(combinedPath).Close();
                Console.WriteLine("Created " + nameOfPlaylist);
            }
            else
            {
                Console.WriteLine("This name is already used!");
            }
        }

        public void DeletePlaylist(string nameOfPlaylist)
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            string fileName = nameOfPlaylist + ".txt"; 
            string filePath = Path.Combine(folderPath, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Console.WriteLine($"{fileName} deleted successfully!");
            }
            else
            {
                Console.WriteLine($"Playlist with name '{fileName}' does not exist!");
            }
        }

        public void ReadPlaylist(string name)
        {
            string filePath = Path.Combine(folderPath, name);

            try
            {
                string[] content = File.ReadAllLines(filePath + ".txt");

                if (content.Length != 0)
                {

                    int lineCount = 1;
                    Console.WriteLine("----------Musics in PlayList---------");
                    Console.WriteLine();
                    foreach (string line in content)
                    {
                        Console.Write(lineCount + ": ");
                        Console.WriteLine(line);
                        lineCount++;
                    }
                    Console.WriteLine();

                    Console.WriteLine("-------------------------------------");

                } else
                {
                    Console.WriteLine("Playlist is empty");
                }
            }
            catch (FileNotFoundException){
                Console.WriteLine("Enter Name Correcly.");
            }
            catch (Exception)
            {
                Console.WriteLine("something went wrong");
            }
            

            }

        public void AddToPlaylist(string playlistName, string newSong)
        {
            string filePath = Path.Combine(folderPath, playlistName + ".txt");

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Playlist \"{playlistName}\" does not exist.");
                    return;
                }

                File.AppendAllText(filePath, newSong + Environment.NewLine);

                Console.WriteLine($"Added \"{newSong}\" to playlist \"{playlistName}\".");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong while adding to the playlist: " + ex.Message);
            }
        }

        public bool checkIfSongExists(string name)
        {
            string filePath = Path.Combine(folderPath, name + ".txt");

            if (File.Exists(filePath)) { 
            return true;
            } else { return false; }
        }

    }

}


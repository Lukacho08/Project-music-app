//using Project;


//string path = "C:\\Users\\Luka\\source\\repos\\Project\\Project\\Data\\testData.txt";

//if (File.Exists(path))
//{
//    string[] content = File.ReadAllLines(path);
//    int lineCount = 1;
//    foreach (string line in content)
//    {
//        Console.Write(lineCount + ": ");
//        Console.WriteLine(line);
//        lineCount++;
//    }
//}


//while (true)
//{
//    var keyInfo = Console.ReadKey(true);

//    //if (keyInfo.Key == ConsoleKey.A)
//    //{
//    //    keyPressed();
//    //}
//    switch (keyInfo.Key)
//    {
//        case ConsoleKey.A:
//            keyPressed();
//            break;

//    }

//}

//static void keyPressed()
//{
//    EventHandlerForKeys testEvent = new EventHandlerForKeys();
//    testEvent.ClickEvent += (s, arg) =>
//    {
//        Console.WriteLine("clicked A");

//    };
//    testEvent.onClick();
//}
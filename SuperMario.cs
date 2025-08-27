namespace SuperMarioData;


class Program
{
    static void Main(string[] args)
    {
        string file = "characters.txt";
        string? choice;
        do
        {
            Console.WriteLine("1) Read data from file.");
            Console.WriteLine("2) Create file from data.");
            Console.WriteLine("Enter any other key to exit.");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                if (File.Exists(file))
                {
                    int count = 0;
                    StreamReader sr = new(file);
                    while (!sr.EndOfStream)
                    {
                        string? line = sr.ReadLine();
                        string[] arr = String.IsNullOrEmpty(line) ? new string[0] : line.Split('|');
                        if (arr.Length == 3)
                        {
                            Console.WriteLine("Id: {0}\nName: {1}\nRelationship to Mario: {2}", arr[0], arr[1], arr[2]);
                            count++;
                        }
                    }
                    sr.Close();
                    Console.WriteLine("{0} characters saved to file.", count);
                }
                else
                {
                    Console.WriteLine("File does not exist");
                }
            }
            else if (choice == "2")
            {
                // Find the last used ID
                int lastId = 0;
                if (File.Exists(file))
                {
                    using (StreamReader sr = new(file))
                    {
                        while (!sr.EndOfStream)
                        {
                            string? line = sr.ReadLine();
                            string[] arr = String.IsNullOrEmpty(line) ? new string[0] : line.Split('|');
                            if (arr.Length > 0 && int.TryParse(arr[0], out int parsedId) && parsedId > lastId)
                            {
                                lastId = parsedId;
                            }
                        }
                    }
                }

                // Open the file for appending so that new characters are added after existing ones
                using (StreamWriter sw = new(file, append: true))
                {
                    for (int i = 0; i < 7; i++)
                    {
                        Console.WriteLine("Enter a new character (Y/N)?");
                        string? resp = Console.ReadLine()?.ToUpper();
                        if (resp != "Y") { break; }
                        int newId = ++lastId;
                        Console.WriteLine("Enter the character name.");
                        string? name = Console.ReadLine();
                        Console.WriteLine("Enter relationship to Mario.");
                        string? ship = Console.ReadLine();
                        sw.WriteLine("{0}|{1}|{2}", newId, name, ship);
                    }
                }
            }
        } while (choice == "1" || choice == "2");
    }
}
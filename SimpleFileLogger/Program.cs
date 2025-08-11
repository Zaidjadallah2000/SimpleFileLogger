
using Microsoft.VisualBasic;
using System;
using System.IO;
using System.Text;

class Program
{
    static async Task Main()
    {
        string content = $"The user logged in at {DateTime.Now} {Environment.NewLine}";
        string path = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)
                              .Parent
                              .Parent
                              .Parent
                              .FullName;
         
      
         await CreateFile(path, content);
    }
    
    public static async Task CreateFile(string path,string contents)
    {
        try
        {
            string filePath = Path.Combine(path, "log<>ger.txt");
            await File.AppendAllTextAsync(filePath, contents);
        }
        catch (IOException ex)
        {
            contents = $"{DateTime.Now} - Error: {ex.Message} {Environment.NewLine}";
            string PathFileError = Path.Combine(path, "error_logger.txt");
            try
            {
                await File.AppendAllTextAsync(PathFileError, contents);
            }
            catch (IOException ex2)
            {
                Console.WriteLine($"{DateTime.Now} - Error: {ex2.Message} {Environment.NewLine}");
            }

        }
    }
   

}

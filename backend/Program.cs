using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");  //"using anonomous functions"
app.MapGet("hellous/", GetHello);

app.Run();

string GetHello()
{
    var helloFolder = new DirectoryInfo(Directory.GetCurrentDirectory()); //Empty string to see current directory"

    // there is a file with content
    var file = new FileInfo("hello.txt");
    var helloPath = Path.Combine(helloFolder.FullName, "hello.txt");

    // Alternative shorter syntax (same result)
    var helloPath2 = Path.Combine(Directory.GetCurrentDirectory(), "hello.txt");

    // Print to console absolute path (FullName)
    Console.WriteLine($"Reading hello from: {helloPath}");

    var message = File.ReadAllText("hello.txt");
    return "Read from FILE:\n\n" + message;
}

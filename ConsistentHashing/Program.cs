using SystemDesign.ConsistentHashing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseHttpsRedirection();

app.MapGet("/api", () =>
{
    var nodes = new List<StorageNode>
    {
        new StorageNode("A", "192.168.1.0"),
        new StorageNode("B", "192.168.1.1"),
        new StorageNode("C", "192.168.1.2")
    };
    
    // Init
    var ch = new ConsistentHashing(nodes);
    ch.Print();
    
    // Add node
    ch.AddNode(new StorageNode("D", "192.168.1.3"));
    ch.Print();
    
    // Remove node
    ch.RemoveNode(new StorageNode("A", "192.168.1.0"));
    ch.Print();
    
    // Check node where a data belongs to
    Console.WriteLine(ch.AssignNode("Max Payne"));
    Console.WriteLine(ch.AssignNode("Kratos"));
    Console.WriteLine(ch.AssignNode("Joe Miller"));
});

app.Run();


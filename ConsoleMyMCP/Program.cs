using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

// we can create our empty application builder
// to allow use dependency injection & set up server
var build = Host.CreateEmptyApplicationBuilder(settings: null);


// what this will do is we'll look in the assembly for
// anything that we mark as a tool to expose to our clients
// from here we will build and run our application
build.Services
    .AddMcpServer()     // add MCP server
    .WithStdioServerTransport()   // use stdio as transport
    .WithToolsFromAssembly();   // use tools from this assembly

await build.Build().RunAsync();

// we need to create a serials of tools that we want to
// expose to the MCP Server that will be used in the clients

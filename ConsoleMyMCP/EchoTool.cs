using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleMyMCP
{
    [McpServerToolType]
    public static class EchoTool
    {
        // the description is import because that is what the MCP client is going to use to attempt to figure out what tool to invoke
        [McpServerTool, Description("Echoes a message back to the client.")]
        public static void Echo(string message) => Console.WriteLine($"Hello from C# : {message}");

        [McpServerTool, Description("Echoes is reverse the message sent.")]
        public static void ReverseEcho(string message) => Console.WriteLine($"Hello from C# : {message}");


    }
}

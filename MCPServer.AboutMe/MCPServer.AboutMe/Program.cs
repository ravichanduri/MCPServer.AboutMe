using ModelContextProtocol.Server;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        // Determine which transport to use
        // Use HTTP mode only if --http flag is present or running from Visual Studio
        var useHttp = args.Contains("--http") || args.Contains("-h");

        // Default to stdio mode if not explicitly requesting HTTP
        var useStdio = !useHttp || args.Contains("--stdio") || args.Contains("-s");
        useStdio=true;
        if (useStdio)
        {
            await RunStdioMode(args);
        }
        else
        {
            await RunHttpMode(args);
        }
    }

    // ========================================
    // STDIO MODE (for Claude Desktop)
    // ========================================
    static async Task RunStdioMode(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        // Configure logging to go to stderr (so it doesn't interfere with JSON-RPC on stdout)
        builder.Logging.AddConsole(options =>
        {
            options.LogToStandardErrorThreshold = LogLevel.Trace;
        });

        // Add MCP Server with Stdio transport
        builder.Services
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithToolsFromAssembly();

        await builder.Build().RunAsync();
    }

    // ========================================
    // HTTP MODE (for Docker/Web/MCP Inspector)
    // ========================================
    static async Task RunHttpMode(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add CORS
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        // Add MCP Server with HTTP transport
        builder.Services
            .AddMcpServer()
            .WithHttpTransport()
            .WithToolsFromAssembly();

        var app = builder.Build();

        app.UseCors();

        // Map MCP endpoints - this creates /sse and /messages
        app.MapMcp();

        // Add health check
        app.MapGet("/health", () => Results.Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow
        }));

        // Add root endpoint
        app.MapGet("/", () => Results.Ok(new
        {
            message = "Personal Info MCP Server",
            version = "1.0.0",
            mode = "HTTP",
            endpoints = new[] { "/sse", "/messages", "/health" }
        }));

        Console.WriteLine("Starting MCP Server in HTTP mode...");
        Console.WriteLine($"Listening on: {builder.Configuration["ASPNETCORE_URLS"] ?? "http://localhost:5000"}");

        await app.RunAsync();
    }
}
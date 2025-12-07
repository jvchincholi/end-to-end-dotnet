// 1. USING STATEMENTS (Top of file)
using Microsoft.SemanticKernel;
// You need this for the extension methods to work:
using Microsoft.SemanticKernel.Connectors.Google;

// The Top-Level Statements feature removes the need for a static void Main(string[] args) method
// and class Program, making this file the entry point.

// 2. Build the Web Application
var builder = WebApplication.CreateBuilder(args);

// 3. REGISTER SERVICES (DI, Controllers, Swagger, etc.)
// Add services to the container.
// This is typically where you would add Authentication services (JWT Bearer, etc.)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. BUILD THE SEMANTIC KERNEL
var kernel = Kernel.CreateBuilder()
    // This method is now available after installing the Google connector package.
    .AddGoogleAIGeminiChatCompletion( 
        modelId: "gemini-2.5-flash", 
        apiKey: Environment.GetEnvironmentVariable("GEMINI_API_KEY")!)
    .Build();

// 5. REGISTER SKILLS/PLUGINS (Use the Kernel object)
kernel.ImportPluginFromType<EmployeeSkills>();

// **********************************************
// NOTE: CORS Configuration for Classic HTML/JS Frontend
// **********************************************
// This is crucial for allowing your static HTML page to communicate with this API.
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowFrontendApp",
       policy =>
        {
            // 1. Local testing address (e.g., if you open the HTML file directly or use a simple server)
            // 2. The Kubernetes LoadBalancer/Ingress public address for your HTML frontend
            policy.WithOrigins("http://localhost:5000", // Example local server port
                               "http://127.0.0.1:5000", // Common VS Code Live Server port
                               "http://localhost:5000",    // The port Nginx serves from inside the K8s pod
                               "http://your.aws.frontend.url") // Add your K8s Ingress URL later
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
// 6. BUILD THE APPLICATION - This is where 'app' is defined!
var app = builder.Build(); // The 'app' variable is now in scope from here on.
// --- ENDPOINT FOR TESTING THE SKILL (Temporary) ---
app.MapGet("/api/salary-test/{name}", (string name) =>
{
    // Directly call the C# method using the registered skill class
    return EmployeeSkills.GetSalary(name);
});
//.WithOpenApi();

// Enable serving static files from the wwwroot folder
app.UseStaticFiles();

// 2. Configure the HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    // These are often enabled in development for documentation and testing
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection(); // Recommended for production security

// Use the CORS policy defined above
app.UseCors("AllowFrontendApp");

// 3. Define the Minimal API Endpoint (Login)
// C# 10 Minimal API uses app.MapPost for HTTP POST requests

// POST /api/auth/login
app.MapPost("/api/auth/login", (LoginRequest loginRequest) =>
{
    // C# 10 Pattern Matching (loginRequest is not null)
    if (loginRequest is not null)
    {
        // Simple verification for demonstration
        if (loginRequest.Username == "user" && loginRequest.Password == "password123")
        {
            // Use Results.Ok for a clean, typed HTTP 200 response
            return Results.Ok(new { message = "Login successful", token = "fake_jwt_token" });
        }
        
        // Use Results.Unauthorized for a clean HTTP 401 response
        return Results.Unauthorized(); 
    }
    
    return Results.BadRequest(new { message = "Invalid request payload." });

})
.WithName("LoginUser");
// Removed .WithOpenApi() as it is deprecated and OpenAPI documentation is generated automatically

// 4. Run the application
app.Run();


// **********************************************
// C# 10 Features: Record Types for Data Transfer Objects (DTOs)
// **********************************************
// Record types provide immutable properties and value-based equality 
// with less boilerplate than traditional classes.

/// <summary>
/// DTO for the login request payload.
/// </summary>
public record LoginRequest(string Username, string Password);
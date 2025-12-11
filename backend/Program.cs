// 1. USING STATEMENTS (Top of file)
using Microsoft.SemanticKernel;
// You need this for the extension methods to work:
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.Planning.Handlebars;
using Microsoft.SemanticKernel.Functions; // or similar - let's check the docs for v1.x
using Microsoft.SemanticKernel.PromptTemplates.Handlebars; // Often contains execution methods

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var kernel = Kernel.CreateBuilder()
    .AddGoogleAIGeminiChatCompletion( 
        modelId: "gemini-2.5-flash", 
        apiKey: Environment.GetEnvironmentVariable("GEMINI_API_KEY")!)
    .Build();
kernel.ImportPluginFromType<EmployeeSkills>();
#pragma warning disable SKEXP0060
var planner = new HandlebarsPlanner();
#pragma warning restore SKEXP0060
builder.Services.AddCors(options =>
{
    /*options.AddPolicy(name: "AllowSpecificOrigin",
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
        });*/
        options.AddPolicy(name: "AllowAllOrigins",
                      policy  =>
                      {
                          // Allow any origin, header, and method for testing (CORS fix)
                          policy.AllowAnyOrigin()
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
var app = builder.Build();
// ADDED: 2. Apply CORS policy before authorization and endpoint mapping
app.UseCors("AllowAllOrigins");
// app.MapGet("/api/plan-test", async () =>
// {
//     var goal = "What is Sara Smith's salary? Then, write a one-sentence summary of the result.";
    
// #pragma warning disable SKEXP0060
//     // 1. Generate the plan
//     var plan = await planner.CreatePlanAsync(kernel, goal);
    
//     // 2. Execute the plan using the plan object's own InvokeAsync method.
//     // We must declare the correct return type: FunctionResult.
//     var result = await plan.InvokeAsync(kernel); 
    
//     // 3. Extract the final string value.
//     string finalAnswer = result.ToString();
// #pragma warning restore SKEXP0060

//     return Results.Ok(new { Goal = goal, FinalResult = finalAnswer });
// });

app.MapGet("/api/simple-invoke", async () =>
{
    var prompt = "What is the capital of France?";
    
    // Use the simplest core execution method: Kernel.InvokePromptAsync
    var result = await kernel.InvokePromptAsync<string>(prompt);
    
    return Results.Ok(new { Prompt = prompt, Answer = result });
});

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
        if (loginRequest.Username == "user" && loginRequest.Password == "pwd")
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
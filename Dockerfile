# STAGE 1: Build Stage (Uses the large SDK image to compile the code)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies first (faster build cache)
COPY *.csproj .
RUN dotnet restore

# Copy the rest of the source code
COPY . .

# Publish the application (compiles and prepares it for runtime)
RUN dotnet publish -c Release -o /app/publish

# STAGE 2: Final/Runtime Stage (Uses the small, secure runtime image)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Expose the port your application listens on (e.g., 5182)
EXPOSE 5182

# Copy the published output from the build stage
COPY --from=build /app/publish .

# Define the entry point to run the application
ENTRYPOINT ["dotnet", "end-to-end-dotnet.dll"]
# Replace 'YourProjectName.dll' with the actual name of your compiled assembly (e.g., MyMinimalApi.dll)
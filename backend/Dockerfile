# Stage 1: Build the application (Uses SDK image)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["backend/end-to-end-dotnet.csproj", "backend/"]
RUN dotnet restore "backend/end-to-end-dotnet.csproj"
COPY backend/ .
RUN dotnet publish "end-to-end-dotnet.csproj" -c Release -o /app/publish

# Stage 2: Create the final runtime image (Uses lighter ASPNET image)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
# Copy published output from the build stage
COPY --from=build /app/publish .
# The .NET API will listen on port 8080 or 80 inside the container by default
EXPOSE 8080 
ENTRYPOINT ["dotnet", "end-to-end-dotnet.dll"]
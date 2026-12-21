# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["StudentManagement_System.csproj", "./"]
RUN dotnet restore "StudentManagement_System.csproj"

COPY . .
RUN dotnet publish "StudentManagement_System.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Ensure uploads folder exists
RUN mkdir -p /app/wwwroot/uploads/students

EXPOSE 8080
ENTRYPOINT ["sh", "-c", "dotnet StudentManagement_System.dll --urls http://0.0.0.0:${PORT:-8080}"]

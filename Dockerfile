FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore "src/StudentManagementSystem.API/StudentManagementSystem.API.csproj"
RUN dotnet publish "src/StudentManagementSystem.API/StudentManagementSystem.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "StudentManagementSystem.API.dll"]

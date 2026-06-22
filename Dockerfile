FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Lab10-LuzCama.Infrastructure/Lab10-LuzCama.Infrastructure.csproj", "Lab10-LuzCama.Infrastructure/"]
COPY ["Lab10-LuzCama.Application/Lab10-LuzCama.Application.csproj", "Lab10-LuzCama.Application/"]
COPY ["Lab10-LuzCama.Domain/Lab10-LuzCama.Domain.csproj", "Lab10-LuzCama.Domain/"]
RUN dotnet restore "Lab10-LuzCama.Infrastructure/Lab10-LuzCama.Infrastructure.csproj"
COPY . .
WORKDIR "/src/Lab10-LuzCama.Infrastructure"
RUN dotnet publish "Lab10-LuzCama.Infrastructure.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Lab10-LuzCama.Infrastructure.dll"]

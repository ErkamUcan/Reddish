FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Reddish.Api/Reddish.api.csproj", "src/Reddish.Api/"]
COPY ["src/Reddish.Application/Reddish.Application.csproj", "src/Reddish.Application/"]
COPY ["src/Reddish.Domain/Reddish.Domain.csproj", "src/Reddish.Domain/"]
COPY ["src/Reddish.Infrastructure/Reddish.Infrastructure.csproj", "src/Reddish.Infrastructure/"]

RUN dotnet restore "src/Reddish.Api/Reddish.api.csproj"

COPY . .

RUN dotnet publish "src/Reddish.Api/Reddish.api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "Reddish.api.dll"]
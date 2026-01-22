FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

COPY ["StudentMarket/StudentMarket.csproj", "StudentMarket/"]
COPY ["StudentMarket.Tests/StudentMarket.Tests.csproj", "StudentMarket.Tests/"]

RUN dotnet restore "StudentMarket/StudentMarket.csproj"

COPY . .

WORKDIR /src/StudentMarket.Tests
RUN dotnet test

WORKDIR /src/StudentMarket
RUN dotnet publish "StudentMarket.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StudentMarket.dll"]
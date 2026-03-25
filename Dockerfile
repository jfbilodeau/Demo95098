FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Ordo.Web/Ordo.Web.csproj", "src/Ordo.Web/"]
COPY ["src/Ordo.Core/Ordo.Core.csproj", "src/Ordo.Core/"]
RUN dotnet restore "src/Ordo.Web/Ordo.Web.csproj"

COPY . .
WORKDIR /src/src/Ordo.Web
RUN dotnet publish "Ordo.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Ordo.Web.dll"]



FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
# Instalar netcat para wait-for-it
RUN apt-get update && apt-get install -y netcat-openbsd && rm -rf /var/lib/apt/lists/*
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ReservasFondoXYZ.Web/ReservasFondoXYZ.Web.csproj", "ReservasFondoXYZ.Web/"]
COPY ["ReservasFondoXYZ.Business/ReservasFondoXYZ.Business.csproj", "ReservasFondoXYZ.Business/"]
COPY ["ReservasFondoXYZ.Data/ReservasFondoXYZ.Data.csproj", "ReservasFondoXYZ.Data/"]
COPY ["ReservasFondoXYZ.Common/ReservasFondoXYZ.Common.csproj", "ReservasFondoXYZ.Common/"]
RUN dotnet restore "ReservasFondoXYZ.Web/ReservasFondoXYZ.Web.csproj"
COPY . .
WORKDIR "/src/ReservasFondoXYZ.Web"
RUN dotnet build "ReservasFondoXYZ.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ReservasFondoXYZ.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY ReservasFondoXYZ.Web/wait-for-it.sh .
RUN chmod +x wait-for-it.sh
ENTRYPOINT ["./wait-for-it.sh", "sqlserver:1433", "--", "dotnet", "ReservasFondoXYZ.Web.dll"]
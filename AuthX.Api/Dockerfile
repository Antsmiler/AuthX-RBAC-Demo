FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AuthX.Api/AuthX.Api.csproj", "AuthX.Api/"]
COPY ["AuthX.Domain/AuthX.Domain.csproj", "AuthX.Domain/"]
COPY ["AuthX.Application/AuthX.Application.csproj", "AuthX.Application/"]
RUN dotnet restore "AuthX.Api/AuthX.Api.csproj"
COPY . .
WORKDIR "/src/AuthX.Api"
RUN dotnet build "AuthX.Api.csproj" -c Release -o /app/build
RUN dotnet publish "AuthX.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AuthX.Api.dll"]

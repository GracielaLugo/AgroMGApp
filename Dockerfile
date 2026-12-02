FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["AgroMG.Api/AgroMG.Api.csproj", "AgroMG.Api/"]
COPY ["AgroMG.Domain/AgroMG.Domain.csproj", "AgroMG.Domain/"]
COPY ["AgroMG.Infrastructure/AgroMG.Infrastructure.csproj", "AgroMG.Infrastructure/"]
RUN dotnet restore "AgroMG.Api/AgroMG.Api.csproj"

COPY AgroMG.Api/ AgroMG.Api/
COPY AgroMG.Domain/ AgroMG.Domain/
COPY AgroMG.Infrastructure/ AgroMG.Infrastructure/
RUN dotnet publish "AgroMG.Api/AgroMG.Api.csproj" --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
ENV PORT=10000
EXPOSE 10000
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AgroMG.Api.dll"]

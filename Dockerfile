FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY BloomCare.csproj ./
RUN dotnet restore BloomCare.csproj
COPY . .
RUN dotnet publish BloomCare.csproj -c Release -o /out --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /out .
RUN mkdir -p /app/Database && chown -R app:app /app/Database
USER app
ENV ASPNETCORE_URLS=http://+:8080 BLOOMCARE_DB=/app/Database/bloomcare.db
EXPOSE 8080
VOLUME ["/app/Database"]
ENTRYPOINT ["dotnet","BloomCare.dll"]

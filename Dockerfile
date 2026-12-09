# Serves a ready-built app: run `dotnet publish -c Release -o publish` first.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY publish/ .
# The ASP.NET image listens on port 8080 by default.
EXPOSE 8080
ENTRYPOINT ["dotnet", "HelloApi.dll"]

# Serves a ready-built app: run `dotnet publish -c Release -o publish` first.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY publish/ .
# Default port; Render overrides it by setting PORT.
ENV PORT=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "HelloApi.dll"]

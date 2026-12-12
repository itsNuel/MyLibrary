# ---- Build stage: compile and publish the app with the .NET 10 SDK ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore packages first so this layer is cached when only code changes
COPY MyLibrary.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

# ---- Run stage: a smaller image with only the ASP.NET Core runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# SQLite needs a folder the app's non-root user can write to
RUN mkdir -p /app/data && chown $APP_UID /app/data

# The app listens on port 8080 inside the container
ENV ASPNETCORE_HTTP_PORTS=8080
# Store the database in the writable folder
ENV ConnectionStrings__LibraryDatabase="Data Source=/app/data/library.db"
# Render handles HTTPS in front of the app; trust its forwarded headers so the app
# knows the original request was HTTPS (Google login needs the https redirect address)
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "MyLibrary.dll"]
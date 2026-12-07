# Part 1: build the Tailwind CSS
FROM node:20 AS css
WORKDIR /web
COPY src/WashTrack.Web/ ./
RUN npm install
RUN npm run css:build

# Part 2: build the .NET app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
COPY --from=css /web/wwwroot/css/app.min.css ./src/WashTrack.Web/wwwroot/css/app.min.css
RUN dotnet restore
RUN dotnet publish src/WashTrack.Web/WashTrack.Web.csproj -c Release -o /app/publish

# Part 3: the small final image that Render runs
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "WashTrack.Web.dll"]
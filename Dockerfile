# 1. Byg React-klienten
FROM oven/bun:1 AS client
WORKDIR /client
COPY client/package.json client/bun.lock ./
RUN bun install --frozen-lockfile
COPY client/ ./
RUN bun run build

# 2. Byg API'et
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY server/ ./server/
RUN dotnet publish server/API/API.csproj -c Release -o /app

# 3. Kør API'et, som også serverer klienten fra wwwroot
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
COPY --from=client /client/dist ./wwwroot
ENTRYPOINT ["dotnet", "API.dll"]
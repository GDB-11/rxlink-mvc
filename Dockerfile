# syntax=docker/dockerfile:1

# ---- build stage ------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Node/pnpm are needed at build time because RxLink.Mvc.Web.csproj shells
# out to pnpm to build the Tailwind CSS bundle as part of `dotnet publish`.
RUN curl -fsSL https://deb.nodesource.com/setup_20.x | bash - \
    && apt-get install -y --no-install-recommends nodejs \
    && npm install -g pnpm \
    && rm -rf /var/lib/apt/lists/*

# Restore first so this layer is cached unless dependencies change.
COPY Directory.Build.props ./
COPY package.json pnpm-lock.yaml pnpm-workspace.yaml ./
COPY src/RxLink.Mvc.Web/RxLink.Mvc.Web.csproj src/RxLink.Mvc.Web/
COPY src/RxLink.Mvc.ApiClient/RxLink.Mvc.ApiClient.csproj src/RxLink.Mvc.ApiClient/
RUN dotnet restore src/RxLink.Mvc.Web/RxLink.Mvc.Web.csproj

# Now bring in the rest of the source (views, wwwroot, etc.) and publish.
# This also triggers the csproj's TailwindInstall/TailwindBuild MSBuild
# targets, which run `pnpm install` and `pnpm run build:css`.
COPY . .
RUN dotnet publish src/RxLink.Mvc.Web/RxLink.Mvc.Web.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ---- runtime stage ------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Azure Container Apps ingress terminates TLS and forwards plain HTTP to
# this port; 8080 keeps us on the non-privileged port the base image's
# non-root "app" user can bind to.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .

USER $APP_UID
ENTRYPOINT ["dotnet", "RxLink.Mvc.Web.dll"]

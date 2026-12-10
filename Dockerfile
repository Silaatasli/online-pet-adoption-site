# Build stage: restore, build and publish the API.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY PetAdoption.slnx ./
COPY src/PetAdoption.Domain/PetAdoption.Domain.csproj src/PetAdoption.Domain/
COPY src/PetAdoption.Api/PetAdoption.Api.csproj src/PetAdoption.Api/
RUN dotnet restore src/PetAdoption.Api/PetAdoption.Api.csproj

COPY src/ src/
RUN dotnet publish src/PetAdoption.Api/PetAdoption.Api.csproj -c Release -o /app --no-restore

# Runtime stage: only the published files and the ASP.NET runtime.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app ./

# Npgsql looks for the Kerberos library at startup; without it the log shows a harmless error line.
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "PetAdoption.Api.dll"]

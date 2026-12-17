# Build stage: restore, build and publish the API.
# The SDK runs on the machine's own platform and compiles for the target one (amd64 or arm64), so building the
# arm64 image (Apple silicon Macs) does not run the compiler under emulation.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src

COPY PetAdoption.slnx ./
COPY src/PetAdoption.Domain/PetAdoption.Domain.csproj src/PetAdoption.Domain/
COPY src/PetAdoption.Api/PetAdoption.Api.csproj src/PetAdoption.Api/
RUN dotnet restore src/PetAdoption.Api/PetAdoption.Api.csproj -a $TARGETARCH

COPY src/ src/
RUN dotnet publish src/PetAdoption.Api/PetAdoption.Api.csproj -c Release -o /app -a $TARGETARCH --no-restore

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

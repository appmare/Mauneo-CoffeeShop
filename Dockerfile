# Builds the website (src/HarborCoffee.Web) as one native Linux binary with NativeAOT.
# The phone targets are skipped: TargetFrameworks=net11.0 builds only the website's part of the app.
FROM mcr.microsoft.com/dotnet/sdk:11.0-aot AS build
WORKDIR /src
COPY src/ .
RUN dotnet publish HarborCoffee.Web/HarborCoffee.Web.csproj -c Release -r linux-x64 \
    -p:PublishAot=true -p:TargetFrameworks=net11.0 -f net11.0 -o /app

FROM mcr.microsoft.com/dotnet/runtime-deps:11.0
WORKDIR /app
COPY --from=build /app .
# The database lives on a volume, so it survives new versions of the container.
ENV ConnectionStrings__Coffee="Data Source=/data/harbor.db"
VOLUME /data
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["./HarborCoffee.Web"]

# build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY common/Common.Messaging ./common/Common.Messaging
COPY services/NotificationService ./services/NotificationService
RUN dotnet restore services/NotificationService/NotificationService.csproj  && dotnet publish services/NotificationService/NotificationService.csproj -c Release -o /app/publish

# run
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8090
ENTRYPOINT ["dotnet", "NotificationService.dll"]

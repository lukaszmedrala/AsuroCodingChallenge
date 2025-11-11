# build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY common/Common.Messaging ./common/Common.Messaging
COPY services/SubmissionService ./services/SubmissionService
RUN dotnet restore services/SubmissionService/SubmissionService.csproj  && dotnet publish services/SubmissionService/SubmissionService.csproj -c Release -o /app/publish

# run
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SubmissionService.dll"]

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY ConceptifyAPI/*.csproj ./ConceptifyAPI/
RUN dotnet restore ConceptifyAPI/ConceptifyAPI.csproj

COPY ConceptifyAPI/ ./ConceptifyAPI/
RUN dotnet publish ConceptifyAPI/ConceptifyAPI.csproj -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "ConceptifyAPI.dll"]

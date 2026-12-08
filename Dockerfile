FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY hotel.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:7860
EXPOSE 7860
ENTRYPOINT ["dotnet", "hotel.dll"]

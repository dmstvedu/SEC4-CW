FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/SimpleSchedule.Web/SimpleSchedule.Web.csproj", "src/SimpleSchedule.Web/"]
RUN dotnet restore "src/SimpleSchedule.Web/SimpleSchedule.Web.csproj"

COPY ["src/SimpleSchedule.Web/", "src/SimpleSchedule.Web/"]
WORKDIR "/src/src/SimpleSchedule.Web"
RUN dotnet publish "SimpleSchedule.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

RUN mkdir -p /app/App_Data
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SimpleSchedule.Web.dll"]

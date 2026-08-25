FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ToDo.Web/ToDo.Web.csproj", "ToDo.Web/"]
RUN dotnet restore "ToDo.Web/ToDo.Web.csproj"

COPY . ./
RUN dotnet publish -c Release -o /app/out

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/out .

ENTRYPOINT ["dotnet", "ToDo.Web.dll"]
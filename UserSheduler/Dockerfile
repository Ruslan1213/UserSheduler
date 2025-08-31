FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["UserSheduler/UserSheduler.Api.csproj", "UserSheduler/"]
COPY ["Common/Common.csproj", "Common/"]
COPY ["UserSheduler.Domain/UserSheduler.Domain.csproj", "UserSheduler.Domain/"]
COPY ["UserSheduler.Application/UserSheduler.Application.csproj", "UserSheduler.Application/"]
COPY ["UserSheduler.Infrastructure/UserSheduler.Infrastructure.csproj", "UserSheduler.Infrastructure/"]
RUN dotnet restore "UserSheduler/UserSheduler.Api.csproj"

COPY . .
WORKDIR "/src/UserSheduler"
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "UserSheduler.Api.dll"]
# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

ENV CONNECTION_STRING="Data Source=190.85.173.26,1433;Initial Catalog=FinancialAppDB;User ID=dboBank;Password=slizp4TG7iVLEgV1u7OY;Trust Server Certificate=True;"
ENV CONNECTION_STRING_POSTGRES ="Host=190.85.173.26;Port=5432;Database=SGDEA_QA;Username=prod_iam_user;Password=FX6ZyJuCYIbr6kxsnV9O69C0TqyiaDiQ"
ENV OCI_CONFIG_PATH="/app/ConfigOCI/config_oci"
ENV OCI_LOG_GROUP="ocid1.log.oc1.sa-bogota-1.amaaaaaap4ssztiaw5ofhgzqz6ihvvhjppf5mwzmrq4un6dkslhkrr76ntjq"

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Microservice/Ms_bank_crud.csproj", "Microservice/"]
RUN dotnet restore "./Microservice/Ms_bank_crud.csproj"
COPY . .
WORKDIR "/src/Microservice"
RUN dotnet build "./Ms_bank_crud.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Ms_bank_crud.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app

ENV CONNECTION_STRING="Data Source=190.85.173.26,1433;Initial Catalog=FinancialAppDB;User ID=dboBank;Password=slizp4TG7iVLEgV1u7OY;Trust Server Certificate=True;"
ENV CONNECTION_STRING_POSTGRES ="Host=190.85.173.26;Port=5432;Database=SGDEA_QA;Username=prod_iam_user;Password=FX6ZyJuCYIbr6kxsnV9O69C0TqyiaDiQ"
ENV OCI_CONFIG_PATH="/app/ConfigOCI/config_oci"
ENV OCI_LOG_GROUP="ocid1.log.oc1.sa-bogota-1.amaaaaaap4ssztiaw5ofhgzqz6ihvvhjppf5mwzmrq4un6dkslhkrr76ntjq"

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Ms_bank_crud.dll"]

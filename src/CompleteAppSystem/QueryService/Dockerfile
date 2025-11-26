FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /source

# Install EF Core tools globally
RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

COPY *.csproj ./

RUN dotnet restore

COPY . .

EXPOSE 5011

ENTRYPOINT ["dotnet", "watch", "--non-interactive", "--project", "QueryService.csproj"]

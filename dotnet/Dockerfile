# Base image cho SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Đặt thư mục làm việc
WORKDIR /source

# Sao chép file solution và các project file (chỉ metadata, để dotnet restore cache được)
COPY *.sln . 
COPY DataAccess/*.csproj DataAccess/
COPY BusinessObject/*.csproj BusinessObject/
COPY API/*.csproj API/

# Restore dependencies (sẽ được cache nếu csproj không đổi)
WORKDIR /source/DataAccess
RUN dotnet restore

WORKDIR /source/BusinessObject
RUN dotnet restore

WORKDIR /source/API
RUN dotnet restore API.csproj

# Sau khi restore xong mới copy toàn bộ source code
WORKDIR /source
COPY . .

# Build ứng dụng
WORKDIR /source/API
RUN dotnet publish -c Release -o /app

# Base image cho runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

# Set múi giờ Việt Nam
ENV TZ=Asia/Ho_Chi_Minh
RUN apt-get update && apt-get install -y tzdata && \
    ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone && \
    apt-get clean

# Làm việc tại /app
WORKDIR /app

# Copy file build từ bước trước
COPY --from=build /app .

# Mở port
EXPOSE 8003

# Chạy app
USER $APP_UID
ENTRYPOINT ["dotnet", "API.dll", "--urls", "http://0.0.0.0:8003"]

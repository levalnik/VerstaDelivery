## Запуск

0. Копируйте репозиторий. 
1. Запустите PostgreSQL через Docker:
docker compose up -d
2. Перейдите в корень репозитория:
cd /Ваш/путь/до проекта/Versta-Delivery
3. Соберите проект:
dotnet build Versta-Delivery.slnx
5. Запустите API:
dotnet run --project src/Presentation/OrderApi/OrderApi.csproj
5. Откройте браузер по адресу:
https://localhost:5001

## Тесты

Запуск интеграционных тестов:
cd /ваш/путь/до проекта/Versta-Delivery
dotnet test Versta-Delivery.slnx --no-restore

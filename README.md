## Запуск

0. Копируйте репозиторий.
```
git clone [git@github.com:levalnik/VerstaDelivery.git](https://github.com/levalnik/VerstaDelivery.git)
```
или через кнопку Clone в Rider
2. Запустите PostgreSQL через Docker:
```
docker compose up -d
```
3. Перейдите в корень репозитория:
```
cd /Ваш/путь/до проекта/Versta-Delivery
```
5. Соберите проект:
```
dotnet build Versta-Delivery.slnx
```
7. Запустите API:
```
dotnet run --project src/Presentation/OrderApi/OrderApi.csproj
```
5. Откройте браузер по адресу:
```
https://localhost:5001
```

## Тесты

Запуск интеграционных тестов:
```
cd /ваш/путь/до проекта/Versta-Delivery
dotnet test Versta-Delivery.slnx --no-restore
```

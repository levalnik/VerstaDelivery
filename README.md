## Запуск

0. Копируйте репозиторий.
```
git clone https://github.com/levalnik/VerstaDelivery.git
```
или через кнопку Clone в Rider
2. Перейдите в корень репозитория:
```
cd /Ваш/путь/до проекта/VerstaDelivery
```
3. Запустите PostgreSQL через Docker:
```
cd VerestaDeliveryService
```
и
```
docker compose up -d
```
(Docker должен быть запущен)
4. Соберите проект:
```
cd ..
```
и
```
dotnet build Versta-Delivery.slnx
```
5. Запустите API:
```
cd VerstaDeliveryService
```
и
```
dotnet run
```
6. Откройте браузер по адресу:
```
https://localhost:5000
```

## Тесты

Запуск интеграционных тестов:
```
cd /ваш/путь/до проекта/VerstaDelivery
dotnet test Versta-Delivery.slnx --no-restore
```

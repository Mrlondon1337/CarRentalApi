# CarRentalApi

# Система учета аренды автомобилей

## Технологии
- C# / .NET 8
- ASP.NET Core Web API
- Windows Forms
- JSON (System.Text.Json)

## Запуск
1. Запустите `CarRentalApi` – REST API на https://localhost:7081
2. Запустите `CarRentalClient` – Windows Forms приложение

## API Endpoints
- GET /api/requests – получить все заявки
- POST /api/requests – создать заявку
- PUT /api/requests/{id} – обновить заявку
- DELETE /api/requests/{id} – удалить заявку
- PUT /api/requests/{id}/status – изменить статус

## Хранение данных
Файл `Data/requests.json` в папке с исполняемым файлом API.

# Интернет-магазин - Backend (ASP.NET Core + PostgreSQL)

Этот репозиторий содержит backend-часть интернет-магазина, реализованную на **ASP.NET Core Web API** с использованием **Entity Framework Core** и базы данных **PostgreSQL**.

## 🧱 Технологии

- **C#**
- **ASP.NET Core 8.0**
- **Entity Framework Core 8.0**
- **PostgreSQL**
- **xUnit** (для unit-тестов)

## 📋 Функционал API

- Получение списка товаров
- Получение одного товара по ID
- Добавление нового товара
- Удаление товара по ID
- Поиск по категории

## 🚀 Запуск приложения

### 1. Установка зависимостей

Убедитесь, что у вас установлены:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/download/) 

### 2. Настройка подключения к БД

Откройте файл appsettings.json и убедитесь, что строка подключения указывает на ваш сервер PostgreSQL:

```
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ShopDb;Username=shop_user;Password=Qwerty123;"
  }
}
```
### 3. Восстановление зависимостей

В корне проекта выполните

``` 
dotnet restore
```

### 4. Выполните миграции

``` 
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Запуск приложения

```
dotnet run
```

Приложение будет доступно по адресам:
- http://localhost:5000
- http://localhost:7000


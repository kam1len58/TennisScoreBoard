# **Проект “Табло теннисного матча”**

## Описание проекта
REST API для подсчёта очков в теннисном матче и просмотра завершённых матчей. Позволяет создавать матч между двумя игроками, начислять очки, получать текущий счёт матча и смотреть список завершённых матчей с поиском по имени игрока.

Подробное техническое задание доступно по ссылке:
[ТЗ проекта](https://zhukovsd.github.io/java-backend-learning-course/projects/tennis-scoreboard/)

![CI](https://github.com/kam1len58/TennisScoreBoard/actions/workflows/ci.yml/badge.svg)

## Ссылка на приложение
Приложение не задеплоено, запускается локально: http://localhost:5108
(порт можно изменить в файле `TennisScoreBoard.API/Properties/launchSettings.json`)

---

Приложение написано на языке C# в ООП-стиле с использованием:

*   **ASP.NET Core Web API** (.NET 10)
*   **REST API**
*   **Swagger UI** (документация API): http://localhost:5108/swagger
*   **Dapper + Npgsql**
*   **PostgreSQL**
*   **xUnit** (31 юнит-тест бизнес-логики)
*   **GitHub Actions** (CI: restore → build → test)
*   **Docker** (Dockerfile в `TennisScoreBoard.API`)

---

## Запуск

```bash
# строка подключения хранится в user-secrets, не в репозитории
dotnet user-secrets set "ConnectionStrings:TennisScoreBoard" "Host=127.0.0.1;Port=5433;Database=tennis_scoreboard;Username=postgres;Password=ВАШ_ПАРОЛЬ" --project TennisScoreBoard.API

dotnet run --project TennisScoreBoard.API

# тесты
dotnet test TennisScoreBoard.Tests/TennisScoreBoard.Tests.csproj
```

Незавершённые матчи хранятся в памяти приложения (в потокобезопасной коллекции), поэтому после перезапуска они пропадают — это поведение по ТЗ.

---

## База данных:

### Таблица `players` — игроки
| Колонка | Тип | Комментарий |
|-----|----------|--------|
| id | int | Первичный ключ, автоинкремент |
| name | varchar(100) | Имя игрока, уникальный индекс |

#### Пример записи в таблице:
| id | name |
|-----|----------|
| 1 | Ivan |

### Таблица `matches` — завершённые матчи
| Колонка | Тип | Комментарий |
|-----|----------|--------|
| id | int | Первичный ключ, автоинкремент |
| player1 | int | ID первого игрока, `внешний ключ на players.id` |
| player2 | int | ID второго игрока, `внешний ключ на players.id` |
| winner | int | ID победителя, `внешний ключ на players.id` |

#### Пример записи в таблице для матча Ivan — Petr:
| id | player1 | player2 | winner |
|-----|----------|--------|-----|
| 1 | 1 | 2 | 1 |

В БД сохраняются только доигранные матчи, в момент завершения матча.

---

## Реализованные запросы:
* **GET-запросы**
  * `/matches` - Получение списка завершённых матчей (`page`, `player_name`)
  * `/matches/{uuid}` - Получение текущего счёта матча
* **POST-запросы**
  * `/matches` - Создание нового матча (`firstPlayerName`, `secondPlayerName`)
  * `/matches/{uuid}/point` - Начисление очка игроку (`name`)

### Пример запроса и ответа счёта:
`POST /matches/1d5e5fb4-5203-4933-8278-486f3d8db2ca/point`

```json
{
  "name": "Ivan"
}
```

```json
{
  "firstPlayer": {
    "name": "Ivan",
    "points": "40",
    "games": 2,
    "sets": 0,
    "tieBreakPoints": null
  },
  "secondPlayer": {
    "name": "Petr",
    "points": "AD",
    "games": 3,
    "sets": 1,
    "tieBreakPoints": null
  },
  "winnerName": null
}
```

В тай-брейке поле `points` равно `null`, а `tieBreakPoints` содержит очки тай-брейка.

В случае ошибки ответ содержит сообщение:

```json
{
  "message": "Match '1d5e5fb4-5203-4933-8278-486f3d8db2ca' not found."
}
```

---

## Схема базы данных

```
players                          matches
+----+--------------+            +----+---------+---------+--------+
| id | name         |            | id | player1 | player2 | winner |
+----+--------------+            +----+---------+---------+--------+
   ^                                |         |         |
   |                                |         |         |
   +--------------------------------+         |         |
   +------------------------------------------+         |
   +----------------------------------------------------+
```

Матч ссылается на `players` трижды: первый игрок, второй игрок, победитель.

# calculator-api

Веб-сервіс калькулятора на C# / ASP.NET Core 10. Операції виконують бібліотеки
`Calculator.Core` і `Calculator.Engineering` з лабораторної роботи № 1, сервіс
відкриває їх через HTTP і відповідає у форматі JSON.

| Запит | Відповідь |
|---|---|
| `GET /` | версія сервісу, ім'я пода, перелік операцій |
| `GET /api/divide?a=10&b=4` | `{ "operation": "divide", "a": 10, "b": 4, "result": 2.5 }` |
| `GET /api/sqrt?a=16` | операція з одним операндом |
| `GET /healthz` | стан застосунку для проб Kubernetes |

Помилки обчислення (ділення на нуль, недопустимий операнд, переповнення) повертають
код 400 і пояснення, невідома операція - код 404.

## Збірка і запуск

```
dotnet test
docker build --build-arg VERSION=1.0.0 -t calculator-api:1.0.0 .
docker run --rm -p 8080:8080 calculator-api:1.0.0
```

## CI/CD

Після зміни коду в гілці `main` GitHub Actions проганяє тести, збирає образ з наступним номером
версії `1.0.N`, публікує його в GitHub Container Registry і записує версію в чарт репозиторію
[calculator-charts](https://github.com/I-talisman/calculator-charts). Argo CD стежить за цим
чартом і сам оновлює застосунок у кластері.

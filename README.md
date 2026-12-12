# ExamQA

API тестове за StorySpoil с NUnit и RestSharp.

Базовият адрес на API-то е `http://144.91.123.158:100`.

## Тестове

Тестовете са в `Exam/UnitTest1.cs` и минават в този ред:

1. Създаване на story с задължителните полета. Отговорът е `201`, връща `storyId` и съобщение `Successfully created!`.
2. Редакция на създадения story. Отговорът е `200` и `Successfully edited`.
3. Списък на всички stories. Отговорът е `200` и непразен масив.
4. Изтриване на създадения story. Отговорът е `200` и `Deleted successfully!`.
5. Създаване без задължителните полета. Отговорът е `400`.
6. Редакция на несъществуващ story. Отговорът е `404` и `No spoilers...`.
7. Изтриване на несъществуващ story. Отговорът е `400` и `Unable to delete this story spoiler!`.

`storyId` от първия тест се пази в статично поле и се ползва за редакцията и изтриването.

## Пускане локално

Нужен е .NET SDK 10.

```powershell
dotnet test Exam.slnx
```

## CI

При push към `main` workflow-ът `.github/workflows/ci.yml` прави checkout, инсталира .NET 10, restore, build и пуска тестовете.

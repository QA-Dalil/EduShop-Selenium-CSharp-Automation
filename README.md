**Current coverage:** 25 cases across SEL-01–13. Previous full regression: **21 passed, 2 failed** out of 23 cases (BUG-01 and BUG-02). Latest SEL-04/SEL-12 verification: **3 passed, 1 failed** (BUG-03), repeated without another database reset. A full 25-case regression has not yet been run.

<div align="center">

# EduShop Selenium C# Automation

**Excel-driven UI testing with PostgreSQL verification**

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Selenium](https://img.shields.io/badge/Selenium-43B02A?style=flat-square&logo=selenium&logoColor=white)
![MSTest](https://img.shields.io/badge/MSTest-4.5-512BD4?style=flat-square)
![NuGet](https://img.shields.io/badge/NuGet-004880?style=flat-square&logo=nuget&logoColor=white)

![ClosedXML](https://img.shields.io/badge/ClosedXML-Excel%20Data-217346?style=flat-square)
![ExtentReports](https://img.shields.io/badge/ExtentReports-HTML%20Reports-1565C0?style=flat-square)
![Npgsql](https://img.shields.io/badge/Npgsql-Database%20Access-4169E1?style=flat-square)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat-square&logo=docker&logoColor=white)

[Previous full report](TestReport/index.html) · [Latest SEL-04/SEL-12 report](TestReport/SEL04-SEL12/index.html) · [Bug list](Bug_List.xlsx) · [Excel test data](TestData/TestData.xlsx)

</div>

Selenium C# automation for [EduShop](https://github.com/BayanAlhassoun/E-Commerce-test-project-for-API---JMeter---Automation), with Page Objects, Excel-driven cases and PostgreSQL checks.

## Coverage

| Scenarios | Coverage | Cases |
| --- | --- | ---: |
| SEL-01–02 | Login validation, unique registration and separate login | 4 |
| SEL-03–04 | Search, no results and database-backed category checks across all pages | 4 |
| SEL-05–06 | Cart counts, prices, totals and quantity validation | 7 |
| SEL-07 | Wishlist persistence and removal | 1 |
| SEL-08–09 | Checkout, My Orders and address validation | 3 |
| SEL-10 | Valid review followed by invalid review | 1 |
| SEL-11–13 | Admin product/status changes and customer access control; SEL-12 uses 1, 3 and 4 distinct products | 5 |

Four scenarios use `DynamicData`: 14 Excel rows have descriptive names and source-row logs. Cart and new shopping cases create their own data and clean up their products. Shared Fluent Wait and browser-response observation support UI readiness without fixed sleeps.

SEL-04 prepares enough category products to exercise pagination, compares every page with the database and removes its temporary products. The latest verification passed SEL-04 and the 1- and 3-product SEL-12 cases; the 4-product case exposed BUG-03. Product cleanup uses application soft deletion; customer and order records remain.

## Application defects

SEL-06 retains its two legitimate failures; SEL-12 also fails for four distinct products. Assertions preserve the expected application behavior.

| Bug | Expected | Observed |
| --- | --- | --- |
| BUG-01 | Reject quantity above stock 20 | Quantity 21 returned HTTP 200 and persisted |
| BUG-02 | 11 × $39.99 = $439.89 | Subtotal and total were $399.90 |
| BUG-03 | Save Processing for a Pending order with four distinct products | Admin and customer both displayed Shipped |

| Above-stock update | Incorrect quantity-11 total |
| --- | --- |
| ![Above-stock quantity accepted](TestReport/ScreenShots/984e64ee-2c6c-4253-b7d0-129284f06bb1_image.png) | ![Incorrect quantity-11 total](TestReport/ScreenShots/248dda03-48e1-453e-92e3-8e36a0f1283c_image.png) |

![BUG-03: Four-product order shows Shipped instead of Processing](TestReport/SEL04-SEL12/ScreenShots/a2146871-08db-42e2-9052-48b54fc5ab75_image.png)

Details and evidence links are in [Bug_List.xlsx](Bug_List.xlsx).

## Run locally

1. Install **.NET 10 SDK** and **Chrome**; Selenium Manager resolves the driver
2. Start EduShop at frontend `localhost:4200`, API `localhost:5000` and PostgreSQL host port `5433`, with the seeded catalog
3. Configure Windows user variables `EDUSHOP_TEST_DB_CONNECTION_STRING`, `EDUSHOP_ADMIN_EMAIL` and `EDUSHOP_ADMIN_PASSWORD`, then run:

```powershell
dotnet test EduShopTest.slnx
```

Credentials stay outside Git. Login cases generate unique emails from Excel templates; no existing customer is required. The command returns a nonzero exit code while the confirmed application defects remain open.

## Project structure

```text
Data/              Models and configuration
POM/               Page locators and interactions
AssistantMethods/  Excel readers and reusable workflows
Helpers/           Browser, waits, database and reporting
TestMethods/       SEL-01 through SEL-13
TestData/          Excel inputs
TestReport/        HTML, failure images and TRX evidence
```

Download the complete `TestReport` folder and open either HTML report locally with its `ScreenShots` folder beside it; GitHub displays the HTML source. No server is required; CDN styling and charts need internet. Previous full-run evidence is saved under [execution evidence](TestReport/Results/); the latest targeted report is under [SEL04-SEL12](TestReport/SEL04-SEL12/index.html).

Related work: [Manual & API](https://github.com/QA-Dalil/EduShop-QA-Testing) · [Java](https://github.com/QA-Dalil/EduShop-Selenium-Java-Automation) · [JMeter](https://github.com/QA-Dalil/EduShop-JMeter-Performance-Testing)

**Verified results:** SEL-01 through SEL-11: **21 cases, 17 passed, 4 failed**. SEL-11 passed alone and in the full run; a subsequent handoff check hit a registration-field timeout. Failures include two existing cart defects and two authentication-field timeouts.

SEL-12 passed in a separate run: the admin changed the new order to `Processing`, and the customer saw its updated status, total and contents. [SEL-12 report](TestReport/SEL-12/index.html) · [TRX result](TestReport/Results/SEL-12.trx). The full-run results above remain from SEL-01 through SEL-11.

SEL-13 passed separately: a registered customer was redirected from `/admin` to home, the admin dashboard stayed hidden, and the customer session remained active. [SEL-13 report](TestReport/SEL-13/index.html) · [TRX result](TestReport/Results/SEL-13.trx).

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

[Execution report](TestReport/index.html) · [Bug list](Bug_List.xlsx) · [Excel test data](TestData/TestData.xlsx)

</div>

Selenium C# automation for [EduShop](https://github.com/BayanAlhassoun/E-Commerce-test-project-for-API---JMeter---Automation), with Page Objects, Excel-driven cases and PostgreSQL checks.

## Coverage

| Scenarios | Coverage | Cases |
| --- | --- | ---: |
| SEL-01–02 | Login validation, unique registration and separate login | 4 |
| SEL-03–04 | Search, no results and database-backed category checks | 4 |
| SEL-05–06 | Cart counts, prices, totals and quantity validation | 7 |
| SEL-07 | Wishlist persistence and owned-item cleanup | 1 |
| SEL-08 | Checkout confirmation and My Orders total, status and contents | 1 |
| SEL-09 | Checkout field validation from Excel | 2 |
| SEL-10 | Valid review persistence and empty-comment rejection | 1 |
| SEL-11 | Admin-created product discovery from a customer session | 1 |
| SEL-12 | Admin status update verified in the customer’s order | 1 |
| SEL-13 | Customer redirected from admin while retaining the session | 1 |

Four scenarios use `DynamicData`: 14 Excel rows have descriptive names and source-row logs. Shopping cases create their own customers and products, then clean up their cart or wishlist items and products. Shared Fluent Wait and browser-response observation support UI readiness without fixed sleeps.

## Application defects

SEL-06 retains the two confirmed application defects. This run also recorded two authentication-field timeouts; assertions remain unchanged.

The [full run](TestReport/Results/SEL-01-11.trx) recorded two SEL-06 login-field timeouts. A [handoff check](TestReport/Results/SEL-11-handoff-check.trx) passed both affected SEL-06 cases but timed out in SEL-11 registration. [Standalone SEL-11](TestReport/Results/SEL-11.trx) passed. Authentication readiness remains an intermittent limitation; no logic or assertions were changed.

| Bug | Expected | Observed |
| --- | --- | --- |
| BUG-01 | Reject quantity above stock 20 | Quantity 21 returned HTTP 200 and persisted |
| BUG-02 | 11 × $39.99 = $439.89 | Subtotal and total were $399.90 |

| Above-stock update | Incorrect quantity-11 total |
| --- | --- |
| ![Above-stock quantity accepted](TestReport/ScreenShots/1f91e6e1-57d6-4bcd-8372-dfa0ef3e5c08_image.png) | ![Incorrect quantity-11 total](TestReport/ScreenShots/62b7af16-e477-4652-bdd1-48e33bd71d11_image.png) |

Details and evidence links are in [Bug_List.xlsx](Bug_List.xlsx).

## Run locally

1. Install **.NET 10 SDK** and **Chrome**; Selenium Manager resolves the driver
2. Start EduShop at frontend `localhost:4200`, API `localhost:5000` and PostgreSQL host port `5433`, with the seeded catalog
3. Configure Windows user variables `EDUSHOP_TEST_DB_CONNECTION_STRING`, `EDUSHOP_ADMIN_EMAIL` and `EDUSHOP_ADMIN_PASSWORD`, then run:

```powershell
dotnet test EduShopTest.slnx
```

Credentials stay outside Git. Login cases generate unique emails from Excel templates; no existing customer is required. The command returns a nonzero exit code for failures, including the open application defects and intermittent readiness timeouts.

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

Open [the HTML report](TestReport/index.html) with its `ScreenShots` folder beside it. No server is required; CDN styling and charts need internet. Regression and standalone results are saved under [execution evidence](TestReport/Results/).

Related work: [Manual & API](https://github.com/QA-Dalil/EduShop-QA-Testing) · [Java](https://github.com/QA-Dalil/EduShop-Selenium-Java-Automation) · [JMeter](https://github.com/QA-Dalil/EduShop-JMeter-Performance-Testing)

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

## Overview

UI automation for the [EduShop](https://github.com/BayanAlhassoun/E-Commerce-test-project-for-API---JMeter---Automation) storefront, covering accounts, products and carts with C#, MSTest, ClosedXML, Page Objects and ExtentReports.

## Coverage and verified results

The final local Chrome run on **12 December 2026** followed a database reset to the original seed.

| Scenario | Coverage | Individual cases | MSTest result |
| --- | --- | ---: | --- |
| SEL-01 | Valid login, incorrect password and empty fields | 3 | Passed |
| SEL-02 | Unique registration and a separate login | 1 | Passed |
| SEL-03 | Product-name search, description search and no results | 3 | Passed |
| SEL-04 | Books category compared with PostgreSQL records | 1 | Passed |
| SEL-05 | Cart counts, unit price, subtotal and total | 1 | Passed |
| SEL-06 | Quantities 2, 5, 0, -1, Stock+1 and 11 | 6 | Failed: 4 passed, 2 failed |

**MSTest: 5 passed, 1 failed. Individual cases: 13 passed, 2 failed.** The 12 Excel records produced 10 passed and 2 failed child nodes; three scenarios run standalone.

## Findings and evidence

Both findings are **High / API / Open** in [Bug_List.xlsx](Bug_List.xlsx). Verified product: **Clean Code: A Handbook**, ID 10, **$39.99**, seeded stock **80**.

| Bug | Expected behavior | Verified behavior |
| --- | --- | --- |
| BUG-01 · SEL-06 / TC5 | Reject stock+1 and retain quantity 80 | HTTP 200; quantity **81** persisted after reloading |
| BUG-02 · SEL-06 / TC6 | 11 × $39.99 = **$439.89** | Subtotal and total were **$399.90**, one unit short |

Backend cart validation accepts excess stock, while pricing omits one unit above quantity ten. Correct assertions are preserved. Zero was prevented by the disabled Minus button; negative input through product details returned HTTP 400.

| Stock boundary: quantity 81 accepted | Pricing: quantity 11 undercounted |
| --- | --- |
| ![Cart retaining quantity 81 after an above-stock update](TestReport/ScreenShots/75218ecd-4d46-4b9f-85b0-a61eddc17ec7_image.png) | ![Cart showing quantity 11 with an incorrect total of 399.90](TestReport/ScreenShots/3388e744-3a47-44f1-a232-4fb2a0c515ff_image.png) |

## Test design

- Dynamic Excel rows receive descriptive report nodes, and execution continues after individual failures.
- Shared Fluent Wait and observed UI-request responses confirm completion without `Thread.Sleep` or repeated Add clicks.
- Dedicated-customer carts are cleared between cases. Expected amounts use `decimal` and pre-add product prices; category checks use read-only PostgreSQL queries.

## Run locally

1. Install **.NET 10 SDK** and **Chrome**; Selenium Manager resolves the driver.
2. Start EduShop: frontend `localhost:4200`, backend `localhost:5000`, PostgreSQL host port `5433`.
3. Configure the Windows user variable `EDUSHOP_TEST_DB_CONNECTION_STRING` for that database. Keep its value outside Git, then run from this repository:

```powershell
$env:EDUSHOP_TEST_DB_CONNECTION_STRING =
    [Environment]::GetEnvironmentVariable('EDUSHOP_TEST_DB_CONNECTION_STRING', 'User')
dotnet test EduShopTest.slnx
```

## Repository guide

```text
Data/                 Models and shared constants
POM/                  Locators, UI interactions and page waits
AssistantMethods/     Excel readers and reusable workflows
Helpers/              Browser, waits, database and reporting
TestMethods/          Six assignment scenarios and assertions
TestData/TestData.xlsx Login, Register, Search and CartQuantity
Bug_List.xlsx         Confirmed defects and automatic summary
TestReport/           Final HTML report and two failure screenshots
```

Download `TestReport` and open `index.html` locally. No web server is required; CDN styling/charts need internet. Counts, links and folder portability were verified; visual HTML-browser verification remains pending.

Related work: [Manual & API testing](https://github.com/QA-Dalil/EduShop-QA-Testing) · [Java automation](https://github.com/QA-Dalil/EduShop-Selenium-Java-Automation) · [JMeter performance testing](https://github.com/QA-Dalil/EduShop-JMeter-Performance-Testing)

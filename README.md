# Car Insurance

An ASP.NET MVC web application that gives a visitor a car insurance quote based on the details they enter, and gives staff an admin page listing every quote that has been issued. Built for the ASP.NET MVC Entity Framework assignment on my C# course at The Tech Academy.

## How it works

A visitor fills in the form on **Get a Quote**. The controller takes those details, works out a monthly premium from the pricing rules below, saves the record to the database with Entity Framework, and the quote appears in the list. Staff can open **/Insuree/Admin** to see every quote along with the person's name and email address.

## The pricing rules

Every quote starts at **$50 a month**, then:

| Condition | Effect |
|---|---|
| 18 or under | + $100 |
| 19 to 25 | + $50 |
| 26 or older | + $25 |
| Car year before 2000 | + $25 |
| Car year after 2015 | + $25 |
| Car make is Porsche | + $25 |
| Porsche **and** model is 911 Carrera | + $25 more (so $50 in total) |
| Each speeding ticket | + $10 |
| Has ever had a DUI | + 25% |
| Full coverage | + 50% |

The age brackets use `if / else if / else` so every possible age lands in exactly one bracket, with nobody missed and nobody charged twice. The two percentages are applied last, after all the dollar amounts, so they act on the running total.

## Project structure

- `Models/Insuree.cs` — one person's details and their quote
- `Models/InsuranceEntities.cs` — the `DbContext` that maps `Insuree` to the database
- `Controllers/InsureeController.cs` — CRUD actions, the `CalculateQuote` method and the `Admin` action
- `Views/Insuree/Create.cshtml` — the quote form, with the Quote field deliberately removed so the user cannot set their own price
- `Views/Insuree/Admin.cshtml` — the staff page listing every quote with first name, last name and email

## Running it

1. Open `CarInsurance.sln` in Visual Studio
2. Let NuGet restore the packages listed in `packages.config` (Entity Framework and ASP.NET MVC)
3. Press F5

The database is created automatically by Entity Framework on first run, using the `InsuranceEntities` connection string in `Web.config`, which points at LocalDB.

## Built with

- C# and the .NET Framework 4.7.2
- ASP.NET MVC 5
- Entity Framework 6
- SQL Server LocalDB
- Bootstrap

---

Built by Abdalatif Zidan.

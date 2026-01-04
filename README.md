# Exchange Rate

Overview

The system manages monthly USD exchange-rate data, generates forecasts based on moving averages, and provides analytical matrices for comparison between actual and predicted values. The project includes a database layer, backend service, frontend dashboard, and automated tests.

## Part A — Database

Create a database table storing the average USD exchange rate for each month starting January 2023.
Fields: year, month, month_date (YYYY-MM-01), avg_rate, metadata fields (source, inserted_at).
The table is updated on the 1st of each month with the previous month’s real exchange-rate average.
Validation: month range, positive rate, unique month record.

## Part B — Information System

Develop a frontend interface that retrieves and displays the stored data. Required views:

Monthly Average Line Chart
Visual display of rates over time.

Color-Rated Table
Cells color-mapped from red (lowest) to green (highest).

Search + Month Highlighting
Search box for filtering by month.

Sorting
Sort by month or by average rate (ascending).

Forecast Generation
Approximate forecast for the next month based on the average of the previous 3 months.

Backend endpoints serve monthly data, sorting, searching, and forecasting.

## Part C — Matrices

Generate:

Forecast Matrix: each cell = average of previous 3 months.

Difference Matrix: actual minus forecast.

Additional Summary Row: average difference for each 3-month window.

Matrix Multiplication: product of forecast matrix × difference matrix.

A “Show” button triggers backend retrieval and displays the resulting matrix in a formatted table.

## Tests

Include unit tests for all calculation functions (moving average, matrices, difference rows), integration tests for database operations, and component tests for the frontend.

## swagger

[swagger-url](http://localhost:5000/swagger/index.html)

## 🪄 To run the project

```docker compose up --build```

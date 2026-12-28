# Frends.ODBC.ExecuteQuery

Frends Task to execute ODBC query.

[![Build status](https://github.com/FrendsPlatform/Frends.ODBC/actions/workflows/ExecuteQuery.yml/badge.svg)](https://github.com/FrendsPlatform/Frends.ODBC/actions/workflows/ExecuteQuery.yml)
![Code Coverage](https://app-github-custom-badges.azurewebsites.net/Badge?key=FrendsPlatform/Frends.ODBC/Frends.ODBC.ExecuteQuery|main)
[![Repository License](https://img.shields.io/github/license/FrendsPlatform/Frends.ODBC?label=License)](https://github.com/FrendsPlatform/Frends.ODBC/blob/main/LICENSE)

## Installing

You can install the Task via Frends UI Task View.

## Building

### Clone a copy of the repository

`git clone https://github.com/FrendsPlatform/Frends.ODBC.git`

### Build the project

`dotnet build`

### Run tests

The tests start SQL Server in a Docker container automatically (Testcontainers), so no manual setup is needed, but the machine running them needs:

- Docker (Linux containers)
- A SQL Server ODBC driver: [ODBC Driver 18 or 17 for SQL Server](https://learn.microsoft.com/sql/connect/odbc/download-odbc-driver-for-sql-server), or the legacy `SQL Server` driver shipped with Windows

Run the tests

`dotnet test`

### Create a NuGet package

`dotnet pack --configuration Release`

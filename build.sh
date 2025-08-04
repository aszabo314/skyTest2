#!/bin/bash

dotnet tool restore
dotnet paket restore
dotnet build src/testy2/testy2.fsproj
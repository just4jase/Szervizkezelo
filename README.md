# Szervizkezelő – ASP.NET Core MVC

Autószerviz munkalap-, ügyfél-, jármű- és alkatrészkezelő (EF Core + SQLite + ASP.NET Core Identity).

## Indítás
```
dotnet tool install --global dotnet-ef      # egyszer, ha még nincs
dotnet ef migrations add InitialCreate      # egyszer: létrehozza a Migrations mappát
dotnet run                                  # az induláskor lefut a migráció és a demó adatok betöltése
```
Nyisd meg a konzolon kiírt címet (pl. http://localhost:5000).

Demó belépések: admin / Admin123! ; recepcio / Recepcio123! ; szerelo / Szerelo123!

A projekt a .NET 10-et célozza. Más SDK-nál a `ServiceDesk.csproj`-ban a `TargetFramework`-öt és a csomagverziók átírása szükséges.

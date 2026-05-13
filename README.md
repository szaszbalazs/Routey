# Szakdolgozat

Ez a tárhely a "Projekt Routey" szakdolgozati alkalmazás forráskódját tartalmazza.

## Előfeltételek (Prerequisites)
Az alkalmazás lokális futtatásához az alábbi szoftverek telepítése szükséges:
*   **Backend:** .NET 9.0 SDK, Visual Studio 2022 (vagy kompatibilis IDE)
*   **Frontend:** Node.js, Angular CLI, Visual Studio Code
*   **Adatbázis:** PostgreSQL (pgAdmin 4)
*   **Útvonaltervező:** OpenTripPlanner 2.6.0 (shaded `.jar` verzió)
*   **Egyéb:** Python 3.x környezet

## Telepítés és Konfiguráció

1.  **Adatok előkészítése:** 
    Futtasd a projekt gyökerében található `.bat` kiterjesztésű fájlt. Ez a szkript automatikusan letölti a szükséges külső adatokat (pl. menetrendek, térképek) és megfelelően módosítja a fájlokat az induláshoz.
2.  **Adatbázis kapcsolat beállítása:**
    Indítsd el a lokális PostgreSQL szervert. A backend projektben keresd meg az `appsettings.json` fájlt, és szükség esetén módosítsd a csatlakozási paramétereket (Connection String), illetve a használt portot a saját környezetedhez.
3.  **Adatbázis migrálás (Entity Framework Core):**
    Nyisd meg a backend projektet Visual Studio 2022-ben, nyisd meg a *Package Manager Console*-t (Tools > NuGet Package Manager), majd futtasd le az alábbi parancsot az adatbázis sémák létrehozásához:
    ```bash
    Update-Database

## Indítás

1.  **Frontend**
    ng serve --host 0.0.0.0 --disable-host-check --ssl
2.  **Backend**
    https indítása Visual Studioval
3.  **OTP**
    .bat fájl indítása
4.  **Böngészőben**
    A megfelelően beírt IP címekre https://[cím]/7010/swagger -> backend és https://[cím]/4200/ -> frontend
    Mindkettő indítása szükséges (SSL tanusítvány hiányában külön kattintani kell az indításhoz, ez böngészőnként eltér.)
     
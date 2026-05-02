# Projekt_Routey

Az alkalmazás elindításához szükséges programok: Angular-t kezelő környezet pl VSCode, .NET 9.0-t támogató IDE (pl. Visual Studio 2022). Illetve szükséges a python környezet telepítése, PostgreSQL adatbáziskezelő telepítése, OpenTripPlanner 2.6.0 shaded letöltése. 

A program helyes indítási sorrendje -> A projekthez tartozó .bat kiterjesztésű fájl indítása, amely a szükséges adatokat letöltik és módosítják megfelelően azokat. -> Adatbázis migrálás -> backend https -> frontend.
Az adatbázis-t el kell indítani és a bakendben a megfelelő port-ra átírni. 
Frontend indítása során a megfelelő dependenciákat letöltve a "ng serve --host 0.0.0.0 --disable-host-check --ssl" -el tudunk.
Visual Studio backend részét a https-et kiválasztva tudjuk.
Lokális környezetben tesztelve a 192.168.1.95:4200 -> frontend és a :7010/swagger tudjuk a backendet elérni. 
Fontos a program működéséhez, hogy mindkettő oldalra belépjünk, különben a CORS és egyéb hálózati szabályok nem fogják engedni az elérést a hivatalos SSL hiánya miatt.
Az adatbázis felállításához a .NET EF migrálást javaslom. Ennek menetele: Update-Database (Migráció elméletben tartalmazva van a fájl mellékletben)
Az adatábis megfelelő elindítását PgAdmin 4 programmal vizsgáltam, de a migrálás után nem szükséges ezt elindítani. 
Backend végpontokhoz és teszteléshez a SWAGGER-t ajánlom. 

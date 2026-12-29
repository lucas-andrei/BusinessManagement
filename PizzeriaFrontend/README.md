# Pizzeria — Front-end demo

Aplicație web care demonstrează cum funcționează `PizzeriaAPI`. Fără build, fără
dependențe: trei fișiere statice (`index.html`, `styles.css`, `app.js`) care
rulează direct în browser și consumă API-ul prin `fetch`.

## Ce face

**Tab „Comenzi"**
- Încarcă meniul de mâncare și băuturi (`GET /api/Menus/food`, `GET /api/Menus/beverages`).
- Coș cu adăugare, modificare cantitate, eliminare și total calculat live.
- Trimite comanda (`POST /api/Orders`) și afișează rezultatul (ID, total).

**Tab „Inventar"**
- Creează ingredient (`POST /api/Inventory/ingredients`).
- Creează băutură (`POST /api/Inventory/beverages`).
- Creează produs de mâncare cu rețetă de ingrediente (`POST /api/Inventory/food`).
- Verifică și adaugă stoc pentru ingrediente/băuturi
  (`GET` / `POST /api/Inventory/{ingredients|beverages}/{id}`).

Plus: indicator de stare a conexiunii cu API-ul, notificări (toasts) pentru
succes/eroare, și un buton pentru a schimba adresa API-ului (salvată în
`localStorage`).

## Cum rulezi

1. **Pornește API-ul** (are nevoie de MongoDB pe `localhost:27017`):
   ```bash
   cd PizzeriaAPI
   dotnet run
   ```
   API-ul ascultă pe `http://localhost:5191`.

2. **Servește front-end-ul** pe `http://localhost:5173` (orice server static merge):
   ```bash
   cd PizzeriaFrontend
   python3 -m http.server 5173
   # sau: npx serve -l 5173
   ```

3. Deschide `http://localhost:5173` în browser.

## Configurare

- Adresa implicită a API-ului este `http://localhost:5191`. O poți schimba din
  link-ul „schimbă" din subsolul paginii.
- CORS este permis din `http://localhost:5173` în `PizzeriaAPI/Program.cs`.
  Dacă servești front-end-ul pe alt port, actualizează `WithOrigins(...)` acolo.

# 🚀 Come far partire il progetto

## 1. Scarica il progetto
Clona o scarica la repo dove vuoi.

## 2. Apri il terminale
Vai dentro la cartella del progetto:

```bash
cd percorso/del/progetto
````

## 3. Builda e pubblica

Lancia questo comando:

```bash
dotnet build && dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

Questo:

* Compila il progetto in **Release**
* Crea una versione **self-contained** (quindi non serve avere .NET installato)
* Genera un singolo file `.exe` al percorso `percorso/del/progetto/bin/Release/net9.0/win-x64/publish/`

## 4. Aggiungi il file `settings.json`

Copia il file `settings.json` nella stessa cartella dell’`.exe` che hai appena creato.

---

## ⚙️ Modifica le impostazioni

Vuoi cambiare la grandezza della mappa o quanti ostacoli ci sono?
Apri `settings.json` e modifica i valori.
Ad esempio:

```json
{
  "MapWidth": 25,
  "ObstacleCount": 30
}
```

---

## ✅ Tutto pronto!

Ora puoi semplicemente avviare il file `.exe`.

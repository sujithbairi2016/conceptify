# Port 5000 Already in Use - FIXED

## ✅ Solution

The API was already running. The START-API.bat now automatically kills any existing instance.

## Run the API:

```bash
cd F:\Conceptify\backend
START-API.bat
```

It will:
1. Kill any existing ConceptifyAPI.exe
2. Wait 2 seconds
3. Start fresh on port 5000

## Alternative - Use Different Port:

```bash
cd F:\Conceptify\backend
START-API-5001.bat
```

Uses port 5001 instead.

## Manual Kill (if needed):

```bash
taskkill /F /IM ConceptifyAPI.exe
```

Then run START-API.bat

---

The script is now fixed! Just run START-API.bat again.

import requests
import os
from pathlib import Path

GTFS_URL = "https://go.bkk.hu/api/static/v1/public-gtfs/budapest_gtfs.zip"
TARGET_DIR = "E:\\Digitális oktatás\\.Óbudai Egyetem\\Szakdoga\\Projekt\\Backend\\OTP\\"
FILE_NAME = "budapest_gtfs.zip"

def download_and_save_gtfs(url: str, target_path: str):
    path = Path(target_path)
    path.mkdir(parents=True, exist_ok=True)
    
    full_path = path / FILE_NAME
    
    print(f"Letöltés folyamatban: {url}")
    
    with requests.get(url, stream=True, timeout=60) as response:
        response.raise_for_status()
        
        with open(full_path, "wb") as f:
            for chunk in response.iter_content(chunk_size=8192):
                f.write(chunk)
                
    print(f"Sikeres mentés: {full_path.absolute()}")

if __name__ == "__main__":
    try:
        download_and_save_gtfs(GTFS_URL, TARGET_DIR)
    except Exception as e:
        print(f"Hiba történt: {e}")
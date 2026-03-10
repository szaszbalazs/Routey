import requests
from pathlib import Path

OSM_URL = "https://download.bbbike.org/osm/bbbike/Budapest/Budapest.osm.pbf"
SAVE_PATH = Path("E:\\Digitális oktatás\\.Óbudai Egyetem\\Szakdoga\\Projekt\\Backend\\OTP\\budapest.osm.pbf")

def download_osm_pbf(url: str, output_path: Path):
    output_path.parent.mkdir(parents=True, exist_ok=True)
    
    print(f"Downloading OSM data from {url}...")
    with requests.get(url, stream=True, timeout=120) as r:
        r.raise_for_status()
        with open(output_path, 'wb') as f:
            for chunk in r.iter_content(chunk_size=1024*1024):
                f.write(chunk)
    print(f"Done! Saved to: {output_path.absolute()}")

if __name__ == "__main__":
    download_osm_pbf(OSM_URL, SAVE_PATH)
import requests
import zipfile
import tempfile
import psycopg
from pathlib import Path
from io import BytesIO

GTFS_URL = "https://go.bkk.hu/api/static/v1/public-gtfs/budapest_gtfs.zip"

DB_CONFIG = {
    "dbname": "Routey-GTFS",
    "user": "postgres",
    "password": "asd",
    "host": "localhost",
    "port": 5432,
}

GTFS_ORDER = [
    "agency",
    "calendar",
    "calendar_dates",
    "shapes",
    "stops",
    "routes",
    "trips",
    "stop_times",
    "feed_info"
]

def download_gtfs(url: str) -> BytesIO:
    print("GTFS letöltése folyamatban...")
    response = requests.get(url, timeout=60)
    response.raise_for_status()
    print("Letöltés kész.")
    return BytesIO(response.content)
def extract_zip(zip_bytes: BytesIO, extract_to: Path):
    print("Kicsomagolás...")
    with zipfile.ZipFile(zip_bytes) as z:
        z.extractall(extract_to)
    print("Kicsomagolás kész.")

def copy_file_to_table(conn, file_path: Path):
    table_name = file_path.stem
    print(f"Betöltés: {file_path.name} -> '{table_name}' tábla...")

    with open(file_path, "r", encoding="utf-8-sig") as f:
        
        header_line = f.readline().strip()
        
        f.seek(0)
        
        with conn.cursor() as cur:
            with cur.copy(
                f"""
                COPY {table_name} ({header_line})
                FROM STDIN 
                WITH (
                    FORMAT csv,
                    HEADER true,
                    DELIMITER ',',
                    QUOTE '"',
                    NULL ''
                )
                """
            ) as copy:
                while data := f.read(8192):
                    copy.write(data)
def main():
    try:
        zip_bytes = download_gtfs(GTFS_URL)

        with tempfile.TemporaryDirectory() as tmpdir:
            extract_path = Path(tmpdir)
            extract_zip(zip_bytes, extract_path)

            print("Kapcsolódás az adatbázishoz...")
            with psycopg.connect(**DB_CONFIG) as conn:
                available_files = {p.stem: p for p in extract_path.glob("*.txt")}
                
                for table_name in GTFS_ORDER:
                    if table_name in available_files:
                        try:
                            copy_file_to_table(conn, available_files[table_name])
                            del available_files[table_name]
                        except Exception as e:
                            print(f"HIBA a(z) {table_name} betöltése közben: {e}")
                            conn.rollback()
                            return

                for file_path in available_files.values():
                    try:
                        copy_file_to_table(conn, file_path)
                    except Exception as e:
                        print(f"HIBA a(z) {file_path.name} betöltése közben: {e}")
                        conn.rollback()
                        return

                conn.commit()
                print("--- SIKER! Minden adat véglegesítve az adatbázisban. ---")

    except Exception as e:
        print(f"\nFATAL ERROR: {e}")

if __name__ == "__main__":
    main()
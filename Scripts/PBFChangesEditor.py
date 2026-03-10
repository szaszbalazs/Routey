import osmium
import os
import shutil
import tempfile
from datetime import datetime

script_dir = os.path.dirname(os.path.abspath(__file__))
projekt_dir = os.path.dirname(script_dir)

closures_file = os.path.join(projekt_dir, 'Backend', 'Routey_Backend', 'closures.txt')
otp_folder = os.path.join(projekt_dir, 'Backend', 'OTP')

original_pbf = os.path.join(otp_folder, 'budapest.osm.pbf')
modified_pbf = os.path.join(otp_folder, 'budapest_modified.pbf')
archive_folder = os.path.join(otp_folder, 'archived')

banned_ways = set()

if os.path.exists(closures_file):
    with open(closures_file, 'r') as f:
        for line in f:
            clean_line = line.strip().strip(',') 
            if clean_line.isdigit():
                banned_ways.add(int(clean_line))
    print(f"{len(banned_ways)} lezárt útszakasz beolvasva.")
else:
    print(f"File not found: {closures_file}")

class ModifierHandler(osmium.SimpleHandler):
    def __init__(self, writer):
        super(ModifierHandler, self).__init__()
        self.writer = writer

    def node(self, n):
        self.writer.add_node(n)

    def relation(self, r):
        self.writer.add_relation(r)

    def way(self, w):
        if w.id in banned_ways:
            new_tags = dict(w.tags)
            new_tags['access'] = 'no'
            w = w.replace(tags=new_tags)
        
        self.writer.add_way(w)

if __name__ == '__main__':
    print("Módosítás indítása...")
    
    if not os.path.exists(original_pbf):
        print(f"HIBA: Nem találom az eredeti térképet itt: {original_pbf}")
        exit(1)
        
    temp_output_pbf = os.path.join(tempfile.gettempdir(), 'budapest_modified_temp.pbf')
    if os.path.exists(temp_output_pbf):
        os.remove(temp_output_pbf)
    
    os.chdir(otp_folder)
    
    writer = osmium.SimpleWriter(temp_output_pbf)
    handler = ModifierHandler(writer)
    
    handler.apply_file('budapest.osm.pbf')
    writer.close()
    
    os.chdir(script_dir)
    
    print("Osmium végzett! Fájl áthelyezése a végleges helyére...")

    shutil.move(temp_output_pbf, modified_pbf)
    
    print("Siker! A budapest_modified.pbf a helyére került.")

    try:
        if not os.path.exists(archive_folder):
            os.makedirs(archive_folder)

        today_date = datetime.now().strftime("%Y-%m-%d")
        archived_file_name = f'budapest_{today_date}.osm.pbf'
        archived_path = os.path.join(archive_folder, archived_file_name)

        shutil.move(original_pbf, archived_path)
        print(f"Az eredeti térkép sikeresen archiválva: {archived_path}")

    except Exception as e:
        print(f"Hiba történt az archiválás során: {e}")
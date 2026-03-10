import osmium

banned_ways = set()
with open('../Backend/Routey_Backend/closures.txt', 'r') as f:
    for line in f:
        clean_line = line.strip().strip(',')
        if clean_line.isdigit():
            banned_ways.add(int(clean_line))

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
    print(f"{len(banned_ways)} lezárt útszakasz azonosítva. Módosítás indítása...")

    writer = osmium.SimpleWriter('../Backend/OTP/hungary_modified.pbf')
    handler = ModifierHandler(writer)
    
    handler.apply_file('../Backend/OTP/hungary.osm.pbf')
    
    writer.close()
    print("Siker! A hungary_modified.pbf módosítása elkészült.")
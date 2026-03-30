import osmium

TARGET_WAY_ID = 351425727

class CheckHandler(osmium.SimpleHandler):
    def way(self, w):
        if w.id == TARGET_WAY_ID:
            print("Jelenlegi tagek:")
            for k, v in w.tags:
                if k == 'access' and v == 'no':
                    print(f"  ---> {k}: {v}")
                else:
                    print(f"  {k}: {v}")

if __name__ == '__main__':
    
    handler = CheckHandler()
    
    handler.apply_file('../Backend/OTP/budapest_modified.pbf')
    
    print("\nKeresés befejezve.")
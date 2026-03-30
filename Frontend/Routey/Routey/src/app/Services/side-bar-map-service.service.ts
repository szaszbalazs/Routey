import { Injectable } from '@angular/core';
import { latLng } from 'leaflet';
import { BehaviorSubject, Observable, of, Subject } from 'rxjs';
import { GeocodeResult, ReverseGeocodeResult } from '../map/types/types';
import { HttpClient } from '@angular/common/http';
import { environment } from '../environment';

@Injectable({
  providedIn: 'root'
})


export class SideBarMapServiceService {
  public instanceId = Math.random();
  private backendUrl = `${environment.backendUrl}map/closures`;
  private routeToDrawSource = new BehaviorSubject<any>(null); 
  routeToDraw$ = this.routeToDrawSource.asObservable();
  public favoritesUpdated = new Subject<void>();

  private gpsLocationSource = new BehaviorSubject<{lat: number, lng: number} | null>(null);
  gpsLocation$ = this.gpsLocationSource.asObservable();

  private focusLegSource = new Subject<any>();
  focusLeg$ = this.focusLegSource.asObservable();

  private setRoutePointSource = new Subject<{type: 'start' | 'finish', lat: number, lng: number, name: string}>();
  setRoutePoint$ = this.setRoutePointSource.asObservable();

  getClosures(): Observable<any[]> {
    return this.http.get<any[]>(`${environment.backendUrl}Map/getClosures`);
  }

  deleteClosure(wayId: number): Observable<any> {
    return this.http.delete(`${environment.backendUrl}Map/deleteClosure/${wayId}`);
  }

  setRoutePointFromMap(type: 'start' | 'finish', lat: number, lng: number, name: string) {
    this.setRoutePointSource.next({ type, lat, lng, name });
  }

  updateGpsLocation(coords: {lat: number, lng: number} | null) {
    this.gpsLocationSource.next(coords);
  }
  
  drawRouteOnMap(itinerary: any) {
    this.routeToDrawSource.next(itinerary); 
  }

  focusOnLeg(leg: any) {
    this.focusLegSource.next(leg);
  }

  constructor(private http: HttpClient) {}
  
  notifyFavoritesChanged() {
    this.favoritesUpdated.next();
  }
  sendClosurePoints(points: any[]): Observable<any> {
    const payload = points.map(p => ({
      Lat: p.lat,
      Lng: p.lng
    }));

    return this.http.post(this.backendUrl, payload);
  }

  geocoding = async (address: string) : Promise<Array<GeocodeResult>> => {
    const url = `https://nominatim.openstreetmap.org/search?format=jsonv2&q=${address}`;
    let returnData : any;
    await fetch(url)
      .then(response => response.json())
      .then(data =>  returnData = data)
      .catch(err => console.log(err))
    
    return returnData!;
  }
  
  /* //Ez így a teljes információt visszaadja.
  reverseGeocoding = async (lat : any, lng: any) : Promise<ReverseGeocodeResult> => {
    const url = `https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${lat}&lon=${lng}`;
    let returnData: any;
    await fetch(url)
      .then(response => response.json())
      .then(data => returnData = data)
      .finally()
      .catch(err => console.error(err));
    
  }
  */
  reverseGeocoding = async (lat: number, lng: number): Promise<any> => {
    const url = `https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${lat}&lon=${lng}`;
    
    try {
      const response = await fetch(url);
      const data = await response.json();
      
      if (data.address) {
        const addr = data.address;
        
        const postcode = addr.postcode || '';
        const city = addr.city || addr.town || addr.village || ''; 
        const road = addr.road || '';
        const houseNumber = addr.house_number || '';

        let shortAddress = `${postcode} ${city}`.trim();
        if (road) shortAddress += `, ${road}`;
        if (houseNumber) shortAddress += ` ${houseNumber}.`;

        data.display_name = shortAddress.trim() || data.display_name;
      }

      return data;

    } catch (err) {
      console.error("Reverse geocoding error:", err);
      throw err;
    }
  }

  async searchAddress(query: string): Promise<any[]> {
    if (!query || query.length < 3) return [];
    const url = `https://nominatim.openstreetmap.org/search?format=json&q=${encodeURIComponent(query)}&countrycodes=hu&limit=5&addressdetails=1`;
    
    try {
      const response = await fetch(url);
      const data = await response.json();

      return data.map((item: any) => {
        const addr = item.address;
        
        if (!addr) {
          return { ...item, formattedName: item.display_name };
        }

        const postcode = addr.postcode || '';
        const city = addr.city || addr.town || addr.village || addr.county || '';
        const street = addr.road || addr.pedestrian || addr.square || '';
        const houseNumber = addr.house_number || '';

        const part1 = `${postcode} ${city}`.trim();
        const part2 = `${street} ${houseNumber}`.trim();
        
        const formattedName = [part1, part2].filter(Boolean).join(', ');

        return {
          ...item,
          formattedName: formattedName || item.display_name.split(',').slice(0, 3).join(',')
        };
      });

    } catch (error) {
      console.error('Hiba a címkeresés során:', error);
      return [];
    }
  }
  searchStops(query: string): Observable<any[]> {
    return this.http.get<any[]>(`${environment.backendUrl}Stops/search?query=${query}`);
  }
}


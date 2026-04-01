import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError, of, map } from 'rxjs';
import { environment } from '../environment';

@Injectable({
  providedIn: 'root'
})
export class OtpService {
  private readonly BACKEND_URL = `${environment.backendUrl}RoutePlanner`;

  constructor(private http: HttpClient) {}

  planJourney(
    from: {lat: number, lon: number}, 
    to: {lat: number, lon: number}, 
    dateStr: string, 
    timeStr: string, 
    arriveBy: boolean,
    userPrefs: any
  ): Observable<any> {
    
    const payload = {
      fromLat: from.lat,
      fromLon: from.lon,
      toLat: to.lat,
      toLon: to.lon,
      date: dateStr,
      time: timeStr,
      arriveBy: arriveBy,
      walkSpeed: userPrefs?.walkSpeed ?? 1.33,
      maxWalkDistance: userPrefs?.maxWalkDistance ?? 1500,
      maxTransfers: userPrefs?.maxTransfers ?? 3,
      wheelchair: userPrefs?.wheelChair ?? false
    };

    return this.http.post<any[]>(`${this.BACKEND_URL}/Plan`, payload).pipe(
      catchError((err: any) => {
        console.error("Hiba az útvonaltervezés során:", err);
        return of([]);
      })
    );
  }

  searchStopsOTP(searchQuery: string): Observable<any[]> {
    let params = new HttpParams().set('query', searchQuery);

    return this.http.get(`${this.BACKEND_URL}/SearchStops`, { params }).pipe(
      map((res: any) => {
        const stops = res.data?.stops || [];
        return stops.slice(0, 10).map((s: any) => ({
          ...s,
          id: s.gtfsId
        }));
      }),
      catchError((err: any) => {
        console.error("Hiba a megálló keresésekor:", err);
        return of([]);
      })
    );
  }

  getTripDelay(tripId: string): Observable<any> {
    let params = new HttpParams().set('tripId', tripId);

    return this.http.get(`${this.BACKEND_URL}/TripDelay`, { params }).pipe(
      map((res: any) => res.data?.trip),
      catchError((err: any) => {
        console.error("Hiba a késés lekérdezésekor:", err);
        return of(null);
      })
    );
  }
}
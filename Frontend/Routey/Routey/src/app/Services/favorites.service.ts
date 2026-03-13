import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FavoritesService {
  private baseUrl = 'https://localhost:44362/api/Routey/Favorites';

  constructor(private http: HttpClient) { }

  getRoutes(userId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/${userId}/routes`);
  }

  addRoute(userId: string, routeData: { name: string, routeIds: string, displayPath: string }): Observable<any> {
    return this.http.post(`${this.baseUrl}/${userId}/routes`, routeData);
  }

  addStop(userId: string, stopData: { name: string, stopId: string }): Observable<any> {
    return this.http.post(`${this.baseUrl}/${userId}/stops`, stopData);
  }
  
}
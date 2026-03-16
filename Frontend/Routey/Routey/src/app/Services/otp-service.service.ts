import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OtpService {
  private readonly OTP_GRAPHQL_URL = 'http://localhost:8081/otp/routers/default/index/graphql';

  constructor(private http: HttpClient) {}

  planJourney(from: {lat: number, lon: number}, to: {lat: number, lon: number}, preferredRoutes?: string): Observable<any> {
    
    const now = new Date();
    const dateStr = now.toISOString().split('T')[0];
    const timeStr = now.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });

    const query = `
      query PlanRoute(
        $fromLat: Float!, $fromLon: Float!, 
        $toLat: Float!, $toLon: Float!, 
        $date: String!, $time: String!, 
        $wheelchair: Boolean!, 
        $transferPenalty: Int!, 
        $numItineraries: Int!,
        $walkReluctance: Float!,
        $maxWalkDistance: Float!
      ) {
        plan(
          from: { lat: $fromLat, lon: $fromLon }
          to: { lat: $toLat, lon: $toLon }
          date: $date
          time: $time
          numItineraries: $numItineraries
          wheelchair: $wheelchair
          transferPenalty: $transferPenalty
          walkReluctance: $walkReluctance
          maxWalkDistance: $maxWalkDistance
        ) {
          itineraries {
            duration
            startTime
            endTime
            legs {
              mode
              startTime
              endTime
              duration
              distance
              from { name lat lon stop { code } }
              to { name lat lon stop { code } }
              route { shortName longName color }
              legGeometry { points }
            }
          }
        }
      }
    `;

    const variables = {
      fromLat: from.lat,
      fromLon: from.lon,
      toLat: to.lat,
      toLon: to.lon,
      date: dateStr,
      time: timeStr,
      wheelchair: true,
      transferPenalty: 1200,
      numItineraries: 5,
      walkReluctance: 15.0,
      maxWalkDistance: 1500.0
    };

    return this.http.post(this.OTP_GRAPHQL_URL, { query, variables }).pipe(
      map((res: any) => res.data.plan.itineraries)
    );
  }
}
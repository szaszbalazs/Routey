import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, catchError, of, switchMap } from 'rxjs';
import { environment } from '../environment';

@Injectable({
  providedIn: 'root'
})
export class OtpService {
  private readonly OTP_GRAPHQL_URL = `${environment.otpUrl}`;

  constructor(private http: HttpClient) {}

  private getQuery(): string {
    return `
      query PlanRoute(
        $fromLat: Float!, $fromLon: Float!, 
        $toLat: Float!, $toLon: Float!, 
        $date: String!, $time: String!, 
        $arriveBy: Boolean!,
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
          arriveBy: $arriveBy
          numItineraries: $numItineraries
          wheelchair: $wheelchair
          transferPenalty: $transferPenalty
          walkReluctance: $walkReluctance
          maxWalkDistance: $maxWalkDistance
        ) {
          itineraries {
            duration startTime endTime
            legs {
              mode startTime endTime duration distance
              realTime departureDelay arrivalDelay
              trip { gtfsId }
              from { name lat lon stop { code } }
              to { name lat lon stop { code } }
              route { shortName longName color textColor }
              legGeometry { points }
            }
          }
        }
      }
    `;
  }

  searchStopsOTP(searchQuery: string): Observable<any[]> {
    const query = `
      query SearchStops($searchQuery: String) {
        stops(name: $searchQuery) {
          gtfsId
          name
          lat
          lon
          desc
          wheelchairBoarding
          routes {
            shortName
            color
            textColor
          }
        }
      }
    `;
    
    return this.http.post(this.OTP_GRAPHQL_URL, { query, variables: { searchQuery } }).pipe(
      map((res: any) => {
        const stops = res.data?.stops || [];
        return stops.slice(0, 10).map((s: any) => ({
          ...s,
          id: s.gtfsId
        }));
      }),
      catchError((err) => {
        console.error("Hiba az OTP megálló keresésekor:", err);
        return of([]);
      })
    );
  }

  planJourney(from: {lat: number, lon: number}, to: {lat: number, lon: number}, dateStr: string, timeStr: string, arriveBy: boolean): Observable<any> {
    
    const strictVariables = {
      fromLat: from.lat, fromLon: from.lon,
      toLat: to.lat, toLon: to.lon,
      date: dateStr, time: timeStr,
      arriveBy: arriveBy,
      wheelchair: true,
      transferPenalty: 1200,
      numItineraries: 5,
      walkReluctance: 10.0,
      maxWalkDistance: 1500.0
    };

    const fallbackVariables = {
      ...strictVariables,
      transferPenalty: 600,
      walkReluctance: 4.0,
      maxWalkDistance: 4000.0
    };

    return this.http.post(this.OTP_GRAPHQL_URL, { query: this.getQuery(), variables: strictVariables }).pipe(
      switchMap((res: any) => {
        if (res.errors && res.errors.length > 0) {
          console.warn("GraphQL hiba a szigorú paramétereknél. Fallback indítása...");
          throw new Error('GraphQL Error');
        }
        
        const itineraries = res.data?.plan?.itineraries || [];
        if (itineraries.length === 0) {
          console.warn("Nincs találat a szigorú paraméterekkel. Fallback indítása...");
          throw new Error('No routes found');
        }

        itineraries.forEach((i: any) => i.isFallback = false);
        return of(itineraries);
      }),
      catchError((err) => {
        return this.http.post(this.OTP_GRAPHQL_URL, { query: this.getQuery(), variables: fallbackVariables }).pipe(
          map((fallbackRes: any) => {
            if (fallbackRes.errors || !fallbackRes.data?.plan?.itineraries) {
               return [];
            }
            
            const fallbackItineraries = fallbackRes.data.plan.itineraries;
            fallbackItineraries.forEach((i: any) => i.isFallback = true);
            return fallbackItineraries;
          }),
          catchError(() => of([]))
        );
      })
    );
  }

  getTripDelay(tripId: string): Observable<any> {
    const query = `
      query GetTripDelay($tripId: String!) {
        trip(id: $tripId) {
          id
          stoptimes {
            stop { name }
            departureDelay
            arrivalDelay
            realtimeState
          }
        }
      }
    `;
    return this.http.post(this.OTP_GRAPHQL_URL, { query, variables: { tripId } }).pipe(
      map((res: any) => res.data?.trip)
    );
  }

}
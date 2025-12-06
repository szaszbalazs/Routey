import { Injectable } from '@angular/core';
import { latLng } from 'leaflet';
import { GeocodeResult, ReverseGeocodeResult } from '../map/types/types';

@Injectable({
  providedIn: 'root'
})


export class SideBarMapServiceService {
  
  constructor() { }

  geocoding = async (address: string) : Promise<Array<GeocodeResult>> => {
    const url = `https://nominatim.openstreetmap.org/search?format=jsonv2&q=${address}`;
    let returnData : any;
    await fetch(url)
      .then(response => response.json())
      .then(data =>  returnData = data)
      .catch(err => console.log(err))
    
    return returnData!;
  }

  reverseGeocoding = async (lat : any, lng: any) : Promise<ReverseGeocodeResult> => {
    const url = `https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${lat}&lon=${lng}`;
    let returnData: any;
    await fetch(url)
      .then(response => response.json())
      .then(data => returnData = data)
      .finally()
      .catch(err => console.error(err));
    
    return returnData!;
  }

  async searchAddress(query: string): Promise<any[]> {
    
    if (!query || query.length < 3) return [];
    const url = `https://nominatim.openstreetmap.org/search?format=json&q=${encodeURIComponent(query)}`;
    const response = await fetch(url);
    return await response.json();
  } 
}


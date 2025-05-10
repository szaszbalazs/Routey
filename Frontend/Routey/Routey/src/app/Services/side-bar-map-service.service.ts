import { Injectable } from '@angular/core';
import { latLng } from 'leaflet';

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
  
}

interface GeocodeResult {
  lat: string;
  lon: string;
}

interface ReverseGeocodeResult {
  display_name: string;
  address: {
    road?: string;
    city?: string;
    state?: string;
    country?: string;
    postcode?: string;
  };
}
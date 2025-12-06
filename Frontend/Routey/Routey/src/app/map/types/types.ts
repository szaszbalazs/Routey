export interface ShapePoint {
  id: number;
  shapeId: string;
  shapePtSequence: string;
  shapePtLat: number;
  shapePtLon: number;
  shapeDistTraveled: number;
}

export interface GeocodeResult {
  lat: string;
  lon: string;
}

export interface ReverseGeocodeResult {
  display_name: string;
  address: {
    road?: string;
    city?: string;
    state?: string;
    country?: string;
    postcode?: string;
  };
}
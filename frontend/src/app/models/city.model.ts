export interface City {
  id: number;
  name: string;
  country: string;
  latitude: number;
  longitude: number;
}

export interface CreateCityRequest {
  name: string;
  country: string;
  latitude: number;
  longitude: number;
}

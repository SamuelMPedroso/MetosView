import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { WeatherForecast } from '../models/weather.model';

@Injectable({
  providedIn: 'root'
})
export class WeatherService {
  private baseUrl = 'http://localhost:5000/api/weather';

  constructor(private http: HttpClient) { }

  getLatestWeather(cityId: number): Observable<WeatherForecast> {
    return this.http.get<WeatherForecast>(`${this.baseUrl}/city/${cityId}/latest`);
  }

  getWeatherHistory(cityId: number, days: number = 7): Observable<WeatherForecast[]> {
    return this.http.get<WeatherForecast[]>(`${this.baseUrl}/city/${cityId}/history?days=${days}`);
  }

  refreshWeatherData(cityId: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/city/${cityId}/refresh`, {});
  }
}

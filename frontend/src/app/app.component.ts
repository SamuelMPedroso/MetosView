import { Component, OnInit } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CityService } from './services/city.service';
import { WeatherService } from './services/weather.service';
import { City } from './models/city.model';
import { WeatherForecast } from './models/weather.model';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss'],
  standalone: true,
  imports: [BrowserModule, HttpClientModule, FormsModule, CommonModule]
})
export class AppComponent implements OnInit {
  title = 'Weather App - Aplicação de Meteorologia';
  cities: City[] = [];
  selectedCity: City | null = null;
  currentWeather: WeatherForecast | null = null;
  weatherHistory: WeatherForecast[] = [];
  loading = false;
  error: string | null = null;

  constructor(
    private cityService: CityService,
    private weatherService: WeatherService
  ) { }

  ngOnInit(): void {
    this.loadCities();
  }

  loadCities(): void {
    this.loading = true;
    this.error = null;
    this.cityService.getAllCities().subscribe({
      next: (cities) => {
        this.cities = cities;
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Erro ao carregar cidades. Verifique se o backend está rodando.';
        this.loading = false;
        console.error('Error loading cities:', error);
      }
    });
  }

  selectCity(city: City): void {
    this.selectedCity = city;
    this.currentWeather = null;
    this.weatherHistory = [];
    this.loadWeatherData(city.id);
  }

  loadWeatherData(cityId: number): void {
    this.loading = true;
    this.error = null;

    // Load latest weather
    this.weatherService.getLatestWeather(cityId).subscribe({
      next: (weather) => {
        this.currentWeather = weather;
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Erro ao carregar dados meteorológicos.';
        this.loading = false;
        console.error('Error loading weather:', error);
      }
    });

    // Load weather history
    this.weatherService.getWeatherHistory(cityId, 7).subscribe({
      next: (history) => {
        this.weatherHistory = history;
      },
      error: (error) => {
        console.error('Error loading weather history:', error);
      }
    });
  }

  refreshWeather(): void {
    if (!this.selectedCity) return;

    this.loading = true;
    this.error = null;

    this.weatherService.refreshWeatherData(this.selectedCity.id).subscribe({
      next: () => {
        this.loadWeatherData(this.selectedCity!.id);
      },
      error: (error) => {
        this.error = 'Erro ao atualizar dados meteorológicos.';
        this.loading = false;
        console.error('Error refreshing weather:', error);
      }
    });
  }
}

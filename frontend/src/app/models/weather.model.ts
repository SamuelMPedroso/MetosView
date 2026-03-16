export interface WeatherForecast {
  id: number;
  cityId: number;
  date: Date;
  temperature: number;
  feelsLike: number;
  humidity: number;
  pressure: number;
  windSpeed: number;
  cloudPercentage: number;
  precipitation: number;
  description: string;
  weatherMain: string;
  iconUrl: string;
}

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, retry } from 'rxjs/operators';
import { WeatherResponseDto } from '../models/weather.models';

@Injectable({
  providedIn: 'root'
})
export class WeatherService {
  private apiUrl = '/api/weather';

  constructor(private http: HttpClient) {}

  getWeather(): Observable<WeatherResponseDto> {
    return this.http.get<WeatherResponseDto>(this.apiUrl).pipe(
      retry(3),
      catchError((error) => {
        console.error('Error fetching weather data:', error);
        return throwError(() => new Error('Не удалось загрузить погоду. Попробуйте снова.'));
      })
    );
  }
}

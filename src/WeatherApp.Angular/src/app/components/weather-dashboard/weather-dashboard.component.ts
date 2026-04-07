import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WeatherService } from '../../services/weather.service';
import { WeatherResponseDto } from '../../models/weather.models';
import { CurrentWeatherCardComponent } from '../current-weather-card/current-weather-card.component';
import { HourlyForecastListComponent } from '../hourly-forecast-list/hourly-forecast-list.component';
import { DailyForecastListComponent } from '../daily-forecast-list/daily-forecast-list.component';
import { LoadingIndicatorComponent } from '../loading-indicator/loading-indicator.component';
import { ErrorCardComponent } from '../error-card/error-card.component';

@Component({
  selector: 'app-weather-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    CurrentWeatherCardComponent,
    HourlyForecastListComponent,
    DailyForecastListComponent,
    LoadingIndicatorComponent,
    ErrorCardComponent
  ],
  template: `
    <div class="weather-dashboard">

      @if (isLoading) {
        <app-loading-indicator />
      } @else if (hasError) {
        <app-error-card
          [message]="errorMessage"
          [isRetrying]="isLoading"
          (onRetry)="retry()" />
      } @else if (model && model.currentWeather) {
        <div class="weather-content">
          <app-current-weather-card [weather]="model.currentWeather" />

          @if (model.hourlyForecast && model.hourlyForecast.length > 0) {
            <app-hourly-forecast-list [hours]="model.hourlyForecast" />
          }

          @if (model.dailyForecast && model.dailyForecast.length > 0) {
            <app-daily-forecast-list [days]="model.dailyForecast" />
          }
        </div>
      } @else {
        <div class="weather-card">
          <p>Нажмите кнопку, чтобы загрузить данные о погоде</p>
          <button class="btn-retry" (click)="loadWeatherData()">Загрузить</button>
        </div>
      }
    </div>
  `,
  styleUrl: './weather-dashboard.component.css'
})
export class WeatherDashboardComponent implements OnInit, OnDestroy {
  model: WeatherResponseDto | null = null;
  isLoading = false;
  hasError = false;
  errorMessage = '';
  private loadingTimeout?: number;

  constructor(
    private weatherService: WeatherService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadWeatherData();
  }

  loadWeatherData(): void {
    this.isLoading = true;
    this.hasError = false;
    this.errorMessage = '';

    this.loadingTimeout = setTimeout(() => {
      if (this.isLoading) {
        this.hasError = true;
        this.errorMessage = 'Слишком долгий ответ от сервера.';
        this.isLoading = false;
      }
    }, 30000);

    this.weatherService.getWeather().subscribe({
      next: (data) => {
        this.clearTimeout();
        this.model = data;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.clearTimeout();
        console.error('Error loading weather data:', error);
        this.hasError = true;
        this.errorMessage = this.getErrorMessage(error);
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  retry(): void {
    this.loadWeatherData();
  }

  private getErrorMessage(error: any): string {
    if (error.message) {
      return error.message;
    }
    if (error.status === 0) {
      return 'Нет интернет-соединения. Проверьте сеть.';
    }
    return 'Не удалось загрузить погоду. Попробуйте снова.';
  }

  private clearTimeout(): void {
    if (this.loadingTimeout) {
      clearTimeout(this.loadingTimeout);
      this.loadingTimeout = undefined;
    }
  }

  ngOnDestroy(): void {
    this.clearTimeout();
  }
}

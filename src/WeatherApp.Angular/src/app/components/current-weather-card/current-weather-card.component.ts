import { Component, Input } from '@angular/core';
import { DecimalPipe, DatePipe } from '@angular/common';
import { CurrentWeatherDto } from '../../models/weather.models';

@Component({
  selector: 'app-current-weather-card',
  standalone: true,
  imports: [DecimalPipe, DatePipe],
  template: `
    @if (weather) {
      <div class="weather-card current-weather">

        <div class="city">
          {{ weather.city || 'Неизвестный город' }}
        </div>

        <div class="weather-icon-wrapper">
          @if (weather.iconUrl) {
            <img [src]="weather.iconUrl" [alt]="weather.condition || 'weather icon'" class="weather-icon" loading="lazy" />
          } @else {
            <div class="weather-icon-placeholder">🌤️</div>
          }
        </div>

        <div class="temperature">
          {{ weather.temperatureCelsius !== null ? (weather.temperatureCelsius | number:'1.1-1') + '°C' : '—' }}
        </div>

        <div class="condition">
          {{ weather.condition || 'Нет данных' }}
        </div>

        @if (weather.lastUpdated) {
          <div class="last-updated">
            Последнее обновление: {{ weather.lastUpdated | date:'HH:mm' }}
          </div>
        }
      </div>
    } @else {
      <div class="weather-card current-weather">
        <p>Нет данных о погоде</p>
      </div>
    }
  `,
  styleUrl: './current-weather-card.component.css'
})
export class CurrentWeatherCardComponent {
  @Input() weather: CurrentWeatherDto | null = null;
}

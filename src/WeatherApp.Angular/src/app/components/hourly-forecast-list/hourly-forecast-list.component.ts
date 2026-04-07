import { Component, Input } from '@angular/core';
import { DecimalPipe, DatePipe } from '@angular/common';
import { HourlyForecastDto } from '../../models/weather.models';

@Component({
  selector: 'app-hourly-forecast-list',
  standalone: true,
  imports: [DecimalPipe, DatePipe],
  template: `
    @if (hours && hours.length > 0) {
      <div class="weather-card">
        <h3>Почасовой прогноз</h3>
        <div class="hourly-forecast">
          @for (hour of hours; track hour.time) {
            <div class="hourly-item">
              <div class="hourly-time">{{ hour.time | date:'HH:mm' }}</div>
              <div class="hourly-icon-wrapper">
                @if (hour.iconUrl) {
                  <img [src]="hour.iconUrl" [alt]="hour.condition || 'weather icon'" class="hourly-icon" loading="lazy" />
                } @else {
                  <div class="hourly-icon-placeholder">🌤️</div>
                }
              </div>
              <div class="hourly-temp">
                {{ hour.temperatureCelsius !== null ? (hour.temperatureCelsius | number:'1.0-0') + '°' : '—' }}
              </div>
              @if (hour.condition) {
                <div class="hourly-condition">
                  {{ hour.condition }}
                </div>
              }
            </div>
          }
        </div>
      </div>
    } @else {
      <div class="weather-card">
        <p class="empty-message">Нет данных по часам</p>
      </div>
    }
  `,
  styleUrl: './hourly-forecast-list.component.css'
})
export class HourlyForecastListComponent {
  @Input() hours: HourlyForecastDto[] = [];
}

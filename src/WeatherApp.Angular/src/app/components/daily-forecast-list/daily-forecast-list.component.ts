import { Component, Input } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { DailyForecastDto } from '../../models/weather.models';

@Component({
  selector: 'app-daily-forecast-list',
  standalone: true,
  imports: [DecimalPipe],
  template: `
    @if (days && days.length > 0) {
      <div class="weather-card">
        <h3>Прогноз на {{ days.length >= 3 ? '3 дня' : days.length + ' дн.' }}</h3>
        <div class="daily-forecast">
          @for (day of days; track day.date) {
            <div class="daily-item">
              <div class="day-name">{{ day.dayOfWeek }}</div>
              <div class="daily-icon-wrapper">
                @if (day.iconUrl) {
                  <img [src]="day.iconUrl" [alt]="day.condition || 'weather icon'" class="daily-icon" loading="lazy" />
                } @else {
                  <div class="daily-icon-placeholder">🌤️</div>
                }
              </div>
              <div class="daily-temp">
                {{ day.maxTemperatureCelsius !== null ? (day.maxTemperatureCelsius | number:'1.0-0') + '°' : '—' }}
              </div>
              @if (day.condition) {
                <div class="daily-condition">
                  {{ day.condition }}
                </div>
              }
            </div>
          }
        </div>
        @if (days.length < 3) {
          <div class="incomplete-forecast">
            <p>Доступен прогноз только на {{ days.length === 1 ? '1 день' : days.length + ' дня' }}</p>
          </div>
        }
      </div>
    } @else {
      <div class="weather-card">
        <p class="empty-message">Прогноз временно недоступен</p>
      </div>
    }
  `,
  styleUrl: './daily-forecast-list.component.css'
})
export class DailyForecastListComponent {
  @Input() days: DailyForecastDto[] = [];
}

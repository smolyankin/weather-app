import { Component } from '@angular/core';

@Component({
  selector: 'app-loading-indicator',
  standalone: true,
  template: `
    <div class="loading-container">
      <div class="spinner"></div>
      <p>Загрузка данных о погоде...</p>
    </div>
  `,
  styleUrl: './loading-indicator.component.css'
})
export class LoadingIndicatorComponent {}

import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-error-card',
  standalone: true,
  template: `
    <div class="error-container">
      <div class="error-icon">⚠️</div>
      <h3>Ошибка загрузки</h3>
      <p class="error-message">{{ message }}</p>
      <button
        class="btn-retry"
        (click)="onRetry.emit()"
        [disabled]="isRetrying">
        {{ isRetrying ? 'Повторка...' : 'Попробовать снова' }}
      </button>
    </div>
  `,
  styleUrl: './error-card.component.css'
})
export class ErrorCardComponent {
  @Input() message: string = 'Произошла ошибка. Попробуйте снова.';
  @Input() isRetrying: boolean = false;
  @Output() onRetry = new EventEmitter<void>();
}

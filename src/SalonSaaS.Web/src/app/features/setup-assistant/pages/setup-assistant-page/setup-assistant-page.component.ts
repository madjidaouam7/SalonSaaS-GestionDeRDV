import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';

import { SetupAssistantComponent } from '../setup-assistant/setup-assistant.component';

@Component({
  selector: 'app-setup-assistant-page',
  standalone: true,
  imports: [SetupAssistantComponent],
  templateUrl: './setup-assistant-page.component.html',
  styleUrl: './setup-assistant-page.component.scss'
})
export class SetupAssistantPageComponent {
  private readonly router = inject(Router);

  onSetupDeferred(): void {
    void this.router.navigateByUrl('/dashboard');
  }
}

import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('CaseBridge');

  protected readonly cases = signal<any[]>([]);

  public async loadCases(): Promise<void> {
    const response = await fetch('/api/cases/getAllCases');

    const cases = await response.json();

    this.cases.set(cases);
  } 
}

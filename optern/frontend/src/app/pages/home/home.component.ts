import { Component } from '@angular/core';

@Component({
  selector: 'op-home',
  standalone: true,
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
      <h2 class="text-2xl font-semibold text-white">Welcome to Optern</h2>
      <p class="text-white/80 mt-2">Browse featured opportunities or use the top navigation.</p>
    </div>
  `
})
export class HomeComponent {}
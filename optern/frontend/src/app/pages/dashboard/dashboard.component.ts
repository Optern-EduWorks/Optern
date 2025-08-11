import { Component } from '@angular/core';

@Component({
  selector: 'op-dashboard',
  standalone: true,
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
      <h2 class="text-2xl font-semibold">Dashboard</h2>
      <div class="mt-6 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <div class="p-4 rounded-xl bg-white border border-slate-200">
          <div class="text-slate-500 text-xs">Applications</div>
          <div class="text-2xl font-semibold">42</div>
        </div>
        <div class="p-4 rounded-xl bg-white border border-slate-200">
          <div class="text-slate-500 text-xs">Matches</div>
          <div class="text-2xl font-semibold">18</div>
        </div>
        <div class="p-4 rounded-xl bg-white border border-slate-200">
          <div class="text-slate-500 text-xs">Verified</div>
          <div class="text-2xl font-semibold">12</div>
        </div>
        <div class="p-4 rounded-xl bg-white border border-slate-200">
          <div class="text-slate-500 text-xs">Certificates</div>
          <div class="text-2xl font-semibold">6</div>
        </div>
      </div>
    </div>
  `
})
export class DashboardComponent {}
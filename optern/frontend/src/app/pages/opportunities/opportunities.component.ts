import { Component, inject } from '@angular/core';
import { AsyncPipe, NgFor, NgIf } from '@angular/common';
import { ApiService, Opportunity } from '../../services/api.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'op-opportunities',
  standalone: true,
  imports: [NgIf, NgFor, AsyncPipe],
  template: `
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
      <div class="flex items-center justify-between">
        <h2 class="text-2xl font-semibold">Opportunities</h2>
        <input class="px-3 py-2 rounded-md border border-slate-300" placeholder="Search roles, skills..." />
      </div>
      <div class="mt-6 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        <ng-container *ngIf="opportunities$ | async as ops; else loading">
          <div *ngFor="let op of ops" class="p-5 rounded-xl border border-slate-200 bg-white">
            <div class="font-semibold">{{ op.title }}</div>
            <div class="text-sm text-slate-600 line-clamp-3">{{ op.description }}</div>
            <div class="mt-2 flex flex-wrap gap-2">
              <span *ngFor="let s of op.skills" class="px-2 py-1 text-xs rounded bg-slate-100 border border-slate-200">{{ s }}</span>
            </div>
          </div>
        </ng-container>
        <ng-template #loading>
          <div class="text-slate-600">Loading...</div>
        </ng-template>
      </div>
    </div>
  `
})
export class OpportunitiesComponent {
  private api = inject(ApiService);
  opportunities$: Observable<Opportunity[]> = this.api.getOpportunities();
}
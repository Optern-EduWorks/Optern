import { Component } from '@angular/core';

@Component({
  selector: 'op-login',
  standalone: true,
  template: `
    <div class="min-h-[60vh] grid place-items-center">
      <form class="w-full max-w-md bg-white p-6 rounded-xl shadow">
        <h2 class="text-xl font-semibold">Sign in</h2>
        <div class="mt-4">
          <label class="block text-sm text-slate-600">Email</label>
          <input type="email" class="mt-1 w-full px-3 py-2 border border-slate-300 rounded-md" />
        </div>
        <div class="mt-4">
          <label class="block text-sm text-slate-600">Password</label>
          <input type="password" class="mt-1 w-full px-3 py-2 border border-slate-300 rounded-md" />
        </div>
        <button type="submit" class="mt-6 w-full py-2 rounded-md bg-slate-900 text-white">Sign in</button>
      </form>
    </div>
  `
})
export class LoginComponent {}
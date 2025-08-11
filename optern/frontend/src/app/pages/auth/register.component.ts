import { Component } from '@angular/core';

@Component({
  selector: 'op-register',
  standalone: true,
  template: `
    <div class="min-h-[60vh] grid place-items-center">
      <form class="w-full max-w-lg bg-white p-6 rounded-xl shadow">
        <h2 class="text-xl font-semibold">Create your account</h2>
        <div class="mt-4 grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div>
            <label class="block text-sm text-slate-600">First name</label>
            <input class="mt-1 w-full px-3 py-2 border border-slate-300 rounded-md" />
          </div>
          <div>
            <label class="block text-sm text-slate-600">Last name</label>
            <input class="mt-1 w-full px-3 py-2 border border-slate-300 rounded-md" />
          </div>
        </div>
        <div class="mt-4">
          <label class="block text-sm text-slate-600">Email</label>
          <input type="email" class="mt-1 w-full px-3 py-2 border border-slate-300 rounded-md" />
        </div>
        <div class="mt-4">
          <label class="block text-sm text-slate-600">Password</label>
          <input type="password" class="mt-1 w-full px-3 py-2 border border-slate-300 rounded-md" />
        </div>
        <button type="submit" class="mt-6 w-full py-2 rounded-md bg-slate-900 text-white">Create account</button>
      </form>
    </div>
  `
})
export class RegisterComponent {}
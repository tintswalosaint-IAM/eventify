// ============================================================
// Eventify — Shared API client and utilities
// All pages import this file for common functionality
// ============================================================

const API_BASE = '/api';

// --- Auth helpers ---
// Store user session in localStorage (simple MVP approach)
const Auth = {
  save(data) { localStorage.setItem('eventify_user', JSON.stringify(data)); },
  get() {
    try { return JSON.parse(localStorage.getItem('eventify_user')); }
    catch { return null; }
  },
  token() { return Auth.get()?.token || null; },
  userId() { return Auth.get()?.userId || null; },
  isLoggedIn() { return !!Auth.token(); },
  logout() { localStorage.removeItem('eventify_user'); window.location.href = '/'; }
};

// --- API client ---
// Wraps fetch with auth headers and JSON handling
const api = {
  async request(method, path, body = null) {
    const headers = { 'Content-Type': 'application/json' };
    const token = Auth.token();
    if (token) headers['Authorization'] = `Bearer ${token}`;

    const res = await fetch(API_BASE + path, {
      method,
      headers,
      body: body ? JSON.stringify(body) : null,
    });

    const data = await res.json().catch(() => ({}));

    if (!res.ok) {
      throw { status: res.status, message: data.error || 'Something went wrong.' };
    }
    return data;
  },

  get: (path) => api.request('GET', path),
  post: (path, body) => api.request('POST', path, body),
  put: (path, body) => api.request('PUT', path, body),
  delete: (path) => api.request('DELETE', path),
};

// --- UI helpers ---
function showAlert(containerId, message, type = 'error') {
  const el = document.getElementById(containerId);
  if (!el) return;
  el.innerHTML = `<div class="alert alert-${type}">${message}</div>`;
  el.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
}

function clearAlert(containerId) {
  const el = document.getElementById(containerId);
  if (el) el.innerHTML = '';
}

function setLoading(btnId, loading, text = 'Loading...') {
  const btn = document.getElementById(btnId);
  if (!btn) return;
  btn.disabled = loading;
  btn.dataset.originalText = btn.dataset.originalText || btn.textContent;
  btn.textContent = loading ? text : btn.dataset.originalText;
}

// Format a date string nicely: "2025-06-15" → "15 June 2025"
function formatDate(dateStr) {
  if (!dateStr) return '';
  const d = new Date(dateStr + 'T00:00:00');
  return d.toLocaleDateString('en-ZA', { day: 'numeric', month: 'long', year: 'numeric' });
}

// Get a colour badge class for an event type
function eventTypeBadge(type) {
  const map = {
    'Funeral': 'badge-funeral',
    'Wedding': 'badge-wedding',
    'ChurchService': 'badge-church',
    'Celebration': 'badge-celebration',
  };
  return map[type] || 'badge-draft';
}

function eventTypeLabel(type) {
  const map = {
    'Funeral': 'Funeral',
    'Wedding': 'Wedding',
    'ChurchService': 'Church Service',
    'Celebration': 'Birthday / Celebration',
  };
  return map[type] || type;
}

// Redirect to login if not authenticated
function requireAuth() {
  if (!Auth.isLoggedIn()) {
    window.location.href = '/login.html';
    return false;
  }
  return true;
}

// Update navbar based on auth state
function initNavbar() {
  const user = Auth.get();
  const navActions = document.getElementById('nav-actions');
  if (!navActions) return;

  if (user) {
    navActions.innerHTML = `
      <span style="font-size:0.85rem;color:var(--text-muted)">Hi, ${user.name}</span>
      <a href="/dashboard.html" class="btn btn-ghost btn-sm">Dashboard</a>
      <button onclick="Auth.logout()" class="btn btn-outline btn-sm">Logout</button>
    `;
  } else {
    navActions.innerHTML = `
      <a href="/login.html" class="btn btn-ghost btn-sm">Login</a>
      <a href="/register.html" class="btn btn-primary btn-sm">Sign Up</a>
    `;
  }
}

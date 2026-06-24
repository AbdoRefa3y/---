/**
 * ASA Institute — API Client
 * يربط كل صفحات الـ Frontend بالـ ASP.NET Core Web API
 * غيّر BASE_URL لو الـ API شغال على port مختلف
 */

const API = {
  BASE_URL: 'http://localhost:5000/api',

  // ── مساعد عام للـ fetch ──────────────────────────────────
  async request(method, endpoint, body = null) {
    const opts = {
      method,
      headers: { 'Content-Type': 'application/json' },
    };
    if (body) opts.body = JSON.stringify(body);

    const res = await fetch(this.BASE_URL + endpoint, opts);
    const data = await res.json().catch(() => ({}));

    if (!res.ok) {
      throw { status: res.status, ...data };
    }
    return data;
  },

  get:    (url)        => API.request('GET',    url),
  post:   (url, body)  => API.request('POST',   url, body),
  put:    (url, body)  => API.request('PUT',    url, body),
  patch:  (url, body)  => API.request('PATCH',  url, body),
  delete: (url)        => API.request('DELETE', url),

  // ── Students ─────────────────────────────────────────────
  students: {
    getAll:   (params = {}) => API.get('/students?' + new URLSearchParams(params)),
    getById:  (id)          => API.get(`/students/${id}`),
    getStats: ()            => API.get('/students/stats'),
    create:   (data)        => API.post('/students', data),
    update:   (id, data)    => API.put(`/students/${id}`, data),
    delete:   (id)          => API.delete(`/students/${id}`),
  },

  // ── Attendance ───────────────────────────────────────────
  attendance: {
    getSheet:  (subjectId, date) => API.get(`/attendance/sheet?subjectId=${subjectId}&date=${date}`),
    mark:      (data)            => API.post('/attendance/mark', data),
    getReport: (params = {})     => API.get('/attendance/report?' + new URLSearchParams(params)),
    getAtRisk: (threshold = 75)  => API.get(`/attendance/at-risk?threshold=${threshold}`),
  },

  // ── Schedule ─────────────────────────────────────────────
  schedule: {
    getGrid:  (params = {}) => API.get('/schedule?' + new URLSearchParams(params)),
    getById:  (id)          => API.get(`/schedule/${id}`),
    create:   (data)        => API.post('/schedule', data),
    update:   (id, data)    => API.put(`/schedule/${id}`, data),
    delete:   (id)          => API.delete(`/schedule/${id}`),
  },

  // ── Payments ─────────────────────────────────────────────
  payments: {
    getAll:   (params = {}) => API.get('/payments?' + new URLSearchParams(params)),
    getById:  (id)          => API.get(`/payments/${id}`),
    getStats: (month)       => API.get(`/payments/stats?month=${month || ''}`),
    create:   (data)        => API.post('/payments', data),
    pay:      (id, data)    => API.patch(`/payments/${id}/pay`, data),
    delete:   (id)          => API.delete(`/payments/${id}`),
  },

  // ── Grades ───────────────────────────────────────────────
  grades: {
    getAll:   (params = {}) => API.get('/grades?' + new URLSearchParams(params)),
    getStats: (params = {}) => API.get('/grades/stats?' + new URLSearchParams(params)),
    save:     (data)        => API.post('/grades', data),
    bulkSave: (list)        => API.post('/grades/bulk', list),
    delete:   (id)          => API.delete(`/grades/${id}`),
  },

  // ── Departments / Subjects / Teachers ────────────────────
  departments: {
    getAll:      ()           => API.get('/departments'),
    getSubjects: (params={})  => API.get('/departments/subjects?' + new URLSearchParams(params)),
    getTeachers: (deptId)     => API.get(`/departments/teachers?deptId=${deptId || ''}`),
  },
};

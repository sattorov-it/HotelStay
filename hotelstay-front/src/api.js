// Адрес бэкенда: dotnet run (http) -> 5287, Docker -> 8080
// для Docker создай файл .env с строкой VITE_API_URL=http://localhost:8080/api
const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5287/api";

export function getToken() {
  return localStorage.getItem("token");
}

export function setToken(token) {
  if (token) localStorage.setItem("token", token);
  else localStorage.removeItem("token");
}

// Роль берём из JWT-токена (середина токена - это JSON в base64)
export function getRole() {
  const token = getToken();
  if (!token) return null;
  try {
    const base64 = token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/");
    const payload = JSON.parse(atob(base64));
    const role = payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || payload.role;
    return Array.isArray(role) ? role[0] : role;
  } catch {
    return null;
  }
}

// Одна функция для всех запросов. Возвращает { ok, status, message, data }
export async function request(method, url, body) {
  const headers = { "Content-Type": "application/json" };
  const token = getToken();
  if (token) headers["Authorization"] = "Bearer " + token;

  try {
    const res = await fetch(API_URL + url, {
      method,
      headers,
      body: body ? JSON.stringify(body) : undefined,
    });

    let json = null;
    try {
      json = await res.json();
    } catch {
      // ответ без тела (например 401)
    }

    // токен истёк: выходим на страницу входа
    if (res.status === 401 && token) {
      setToken(null);
      window.location.reload();
    }

    let message = json?.message;
    if (!message && res.status === 401) message = "Нужно войти";
    if (!message && res.status === 403) message = "Нет доступа для вашей роли";

    return { ok: res.ok, status: res.status, message, data: json?.data, json };
  } catch {
    return { ok: false, status: 0, message: "Нет связи с сервером. Запущен ли бэкенд?" };
  }
}

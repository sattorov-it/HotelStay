import { useState } from "react";
import { request, setToken } from "../api";

export default function Login({ onLogin }) {
  const [isRegister, setIsRegister] = useState(false);
  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");

  async function submit(e) {
    e.preventDefault();
    setMessage("");

    if (isRegister) {
      const res = await request("POST", "/auth/register", { fullName, email, password });
      if (res.ok) {
        setMessage("Регистрация прошла. Теперь войдите.");
        setIsRegister(false);
      } else {
        setMessage(res.message || "Ошибка регистрации");
      }
      return;
    }

    const res = await request("POST", "/auth/login", { email, password });
    if (res.ok) {
      setToken(res.data.token);
      onLogin();
    } else {
      setMessage(res.message || "Ошибка входа");
    }
  }

  return (
    <div className="login-page">
      <div className="login-side">
        <div className="door-plate">101</div>
        <h1>HotelStay</h1>
        <p>Номера, гости и брони в одном месте.</p>
      </div>

      <div className="login">
      <h2>{isRegister ? "Регистрация" : "Вход"}</h2>

      <form onSubmit={submit}>
        {isRegister && (
          <input
            placeholder="Имя"
            value={fullName}
            onChange={(e) => setFullName(e.target.value)}
            required
          />
        )}
        <input
          type="email"
          placeholder="Email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />
        <input
          type="password"
          placeholder="Пароль"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />
        <button type="submit">{isRegister ? "Зарегистрироваться" : "Войти"}</button>
      </form>

      {message && <p className="message">{message}</p>}

      <p>
        <a href="#" onClick={(e) => { e.preventDefault(); setIsRegister(!isRegister); setMessage(""); }}>
          {isRegister ? "Уже есть аккаунт? Войти" : "Нет аккаунта? Зарегистрироваться"}
        </a>
      </p>
      </div>
    </div>
  );
}

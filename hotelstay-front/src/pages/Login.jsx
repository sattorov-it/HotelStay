import { useState } from "react";
import { request, setToken } from "../api";

export default function Login({ onLogin }) {
  // login (вход) или register (регистрация гостя)
  const [mode, setMode] = useState("login");
  const [login, setLogin] = useState("");
  const [fullName, setFullName] = useState("");
  const [phone, setPhone] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");

  function goTo(newMode) {
    setMode(newMode);
    setMessage("");
  }

  // вход по телефону и паролю (гость, Admin, Manager, Housekeeper)
  async function doLogin(loginValue, passwordValue) {
    const res = await request("POST", "/auth/login", { login: loginValue, password: passwordValue });
    if (res.ok) {
      setToken(res.data.token);
      onLogin();
    } else {
      setMessage(res.message || "Ошибка входа");
    }
  }

  async function submit(e) {
    e.preventDefault();
    setMessage("");

    if (mode === "register") {
      const res = await request("POST", "/auth/register-guest", { fullName, phone, password });
      if (res.ok) {
        // сразу входим под новым аккаунтом
        await doLogin(phone, password);
      } else {
        setMessage(res.message || "Ошибка регистрации");
      }
      return;
    }

    await doLogin(login, password);
  }

  const titles = {
    login: "Вход",
    register: "Регистрация гостя",
  };

  return (
    <div className="login-page">
      <div className="login-side">
        <div className="door-plate">101</div>
        <h1>HotelStay</h1>
        <p>Номера, гости и брони в одном месте.</p>
      </div>

      <div className="login">
      <h2>{titles[mode]}</h2>

      <form onSubmit={submit}>
        {mode === "login" && (
          <input
            type="tel"
            placeholder="Телефон"
            value={login}
            onChange={(e) => setLogin(e.target.value)}
            required
          />
        )}
        {mode === "register" && (
          <>
            <input
              placeholder="Имя"
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              required
            />
            <input
              type="tel"
              placeholder="Телефон, например +992901234567"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              required
            />
          </>
        )}
        <input
          type="password"
          placeholder="Пароль"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />
        {mode === "register" && (
          <p className="hint">
            Пароль: минимум 6 символов, заглавная и строчная буква, цифра и один спецсимвол (например !).
          </p>
        )}
        <button type="submit">
          {mode === "login" && "Войти"}
          {mode === "register" && "Зарегистрироваться"}
        </button>
      </form>

      {message && <p className="message">{message}</p>}

      <p>
        {mode === "login" && (
          <>
            <a href="#" onClick={(e) => { e.preventDefault(); goTo("register"); }}>Нет аккаунта? Зарегистрироваться как гость</a>
          </>
        )}
        {mode !== "login" && (
          <a href="#" onClick={(e) => { e.preventDefault(); goTo("login"); }}>Назад ко входу</a>
        )}
      </p>
      </div>
    </div>
  );
}

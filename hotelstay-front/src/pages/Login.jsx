import { useState } from "react";
import { request, setToken } from "../api";

export default function Login({ onLogin }) {
  // login, register, forgot (письмо со ссылкой), reset (новый пароль по токену)
  const [mode, setMode] = useState("login");
  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [userId, setUserId] = useState("");
  const [token, setTokenValue] = useState("");
  const [message, setMessage] = useState("");

  function goTo(newMode) {
    setMode(newMode);
    setMessage("");
  }

  async function submit(e) {
    e.preventDefault();
    setMessage("");

    if (mode === "register") {
      const res = await request("POST", "/auth/register", { fullName, email, password });
      if (res.ok) {
        setMessage("Регистрация прошла. Теперь войдите.");
        setMode("login");
      } else {
        setMessage(res.message || "Ошибка регистрации");
      }
      return;
    }

    if (mode === "forgot") {
      const res = await request("POST", "/auth/forgot-password", { email });
      setMessage(res.message);
      if (res.ok) setMode("reset");
      return;
    }

    if (mode === "reset") {
      const res = await request("POST", "/auth/reset-password", { userId, token, newPassword: password });
      if (res.ok) {
        setMessage("Пароль изменён. Теперь войдите.");
        setPassword("");
        setMode("login");
      } else {
        setMessage(res.message || "Ошибка");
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

  const titles = {
    login: "Вход",
    register: "Регистрация",
    forgot: "Забыли пароль",
    reset: "Новый пароль",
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
        {mode === "register" && (
          <input
            placeholder="Имя"
            value={fullName}
            onChange={(e) => setFullName(e.target.value)}
            required
          />
        )}
        {mode !== "reset" && (
          <input
            type="email"
            placeholder="Email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
        )}
        {mode === "reset" && (
          <>
            <input
              placeholder="UserId из письма"
              value={userId}
              onChange={(e) => setUserId(e.target.value)}
              required
            />
            <input
              placeholder="Токен из письма"
              value={token}
              onChange={(e) => setTokenValue(e.target.value)}
              required
            />
          </>
        )}
        {mode !== "forgot" && (
          <input
            type="password"
            placeholder={mode === "reset" ? "Новый пароль" : "Пароль"}
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />
        )}
        <button type="submit">
          {mode === "login" && "Войти"}
          {mode === "register" && "Зарегистрироваться"}
          {mode === "forgot" && "Отправить письмо"}
          {mode === "reset" && "Сменить пароль"}
        </button>
      </form>

      {message && <p className="message">{message}</p>}

      <p>
        {mode === "login" && (
          <>
            <a href="#" onClick={(e) => { e.preventDefault(); goTo("register"); }}>Нет аккаунта? Зарегистрироваться</a>
            <br />
            <a href="#" onClick={(e) => { e.preventDefault(); goTo("forgot"); }}>Забыли пароль?</a>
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

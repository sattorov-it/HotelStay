import { useState, useEffect } from "react";
import { getToken, setToken } from "./api";
import Login from "./pages/Login.jsx";
import Rooms from "./pages/Rooms.jsx";
import Guests from "./pages/Guests.jsx";
import Reservations from "./pages/Reservations.jsx";

const themes = [
  ["classic", "Классика"],
  ["brutal", "Бруталь"],
  ["deco", "Гранд-отель"],
  ["ledger", "Журнал"],
  ["night", "Ночь"],
  ["lagoon", "Лагуна"],
  ["swiss", "Швейцария"],
  ["sunset", "Закат"],
  ["atlas", "Атлас"],
  ["tower", "Башня"],
];

export default function App() {
  const [loggedIn, setLoggedIn] = useState(!!getToken());
  const [page, setPage] = useState("rooms");
  const [theme, setTheme] = useState(localStorage.getItem("theme") || "classic");

  // тема хранится в атрибуте data-theme на <html>
  useEffect(() => {
    document.documentElement.dataset.theme = theme;
    localStorage.setItem("theme", theme);
  }, [theme]);

  const picker = (
    <div className="theme-picker">
      {themes.map(([id, name]) => (
        <button key={id} className={theme === id ? "on" : ""} onClick={() => setTheme(id)}>
          {name}
        </button>
      ))}
    </div>
  );

  function logout() {
    setToken(null);
    setLoggedIn(false);
  }

  if (!loggedIn) {
    return (
      <>
        <Login onLogin={() => setLoggedIn(true)} />
        {picker}
      </>
    );
  }

  return (
    <>
    <div className="layout">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand-plate">H</span>
          HotelStay
        </div>

        <nav>
          <button className={page === "rooms" ? "active" : ""} onClick={() => setPage("rooms")}>
            Номера
          </button>
          <button className={page === "guests" ? "active" : ""} onClick={() => setPage("guests")}>
            Гости
          </button>
          <button className={page === "reservations" ? "active" : ""} onClick={() => setPage("reservations")}>
            Брони
          </button>
        </nav>

        <button className="logout" onClick={logout}>Выйти</button>
      </aside>

      <main className="content">
        {page === "rooms" && <Rooms theme={theme} />}
        {page === "guests" && <Guests />}
        {page === "reservations" && <Reservations />}
      </main>
    </div>
    {picker}
    </>
  );
}

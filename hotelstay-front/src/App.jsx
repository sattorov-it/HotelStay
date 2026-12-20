import { useState, useEffect } from "react";
import { getToken, setToken, getRole } from "./api";
import Login from "./pages/Login.jsx";
import Rooms from "./pages/Rooms.jsx";
import Guests from "./pages/Guests.jsx";
import Reservations from "./pages/Reservations.jsx";
import Cleaning from "./pages/Cleaning.jsx";
import Services from "./pages/Services.jsx";
import Reports from "./pages/Reports.jsx";
import GuestRooms from "./pages/GuestRooms.jsx";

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

// с какой страницы начинать после входа
function startPage(role) {
  if (role === "Housekeeper") return "cleaning";
  if (role === "Guest") return "guest";
  return "rooms";
}

export default function App() {
  const [loggedIn, setLoggedIn] = useState(!!getToken());
  const role = getRole();
  const [page, setPage] = useState(startPage(role));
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
        <Login onLogin={() => { setPage(startPage(getRole())); setLoggedIn(true); }} />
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
          {role === "Housekeeper" ? (
            <button className={page === "cleaning" ? "active" : ""} onClick={() => setPage("cleaning")}>
              Уборка
            </button>
          ) : role === "Guest" ? (
            <button className={page === "guest" ? "active" : ""} onClick={() => setPage("guest")}>
              Номера
            </button>
          ) : (
            <>
              <button className={page === "rooms" ? "active" : ""} onClick={() => setPage("rooms")}>
                Номера
              </button>
              <button className={page === "guests" ? "active" : ""} onClick={() => setPage("guests")}>
                Гости
              </button>
              <button className={page === "reservations" ? "active" : ""} onClick={() => setPage("reservations")}>
                Брони
              </button>
              <button className={page === "services" ? "active" : ""} onClick={() => setPage("services")}>
                Услуги
              </button>
              <button className={page === "reports" ? "active" : ""} onClick={() => setPage("reports")}>
                Отчёты
              </button>
            </>
          )}
        </nav>

        <button className="logout" onClick={logout}>Выйти</button>
      </aside>

      <main className="content">
        {page === "rooms" && <Rooms theme={theme} role={role} />}
        {page === "guests" && <Guests role={role} />}
        {page === "reservations" && <Reservations role={role} />}
        {page === "cleaning" && <Cleaning />}
        {page === "guest" && <GuestRooms />}
        {page === "services" && <Services role={role} />}
        {page === "reports" && <Reports role={role} />}
      </main>
    </div>
    {picker}
    </>
  );
}

import { useState } from "react";
import { getToken, setToken, getRole } from "./api";
import Login from "./pages/Login.jsx";
import Rooms from "./pages/Rooms.jsx";
import Guests from "./pages/Guests.jsx";
import Reservations from "./pages/Reservations.jsx";
import Cleaning from "./pages/Cleaning.jsx";
import Services from "./pages/Services.jsx";
import Reports from "./pages/Reports.jsx";
import GuestRooms from "./pages/GuestRooms.jsx";
import Catalog from "./pages/Catalog.jsx";
import Maintenance from "./pages/Maintenance.jsx";
import { useLang, LangSwitch } from "./i18n.jsx";

// с какой страницы начинать после входа
function startPage(role) {
  if (role === "Housekeeper") return "cleaning";
  if (role === "Guest") return "guest";
  return "rooms";
}

export default function App() {
  const { tr } = useLang();
  const [loggedIn, setLoggedIn] = useState(!!getToken());
  const role = getRole();
  const [page, setPage] = useState(startPage(role));
  const [showCatalog, setShowCatalog] = useState(false);
  function logout() {
    setToken(null);
    setLoggedIn(false);
  }

  if (!loggedIn) {
    if (showCatalog) return <Catalog onLogin={() => setShowCatalog(false)} />;
    return (
      <Login
        onLogin={() => { setPage(startPage(getRole())); setLoggedIn(true); }}
        onCatalog={() => setShowCatalog(true)}
      />
    );
  }

  // пункты меню зависят от роли
  let items = [
    ["rooms", tr("Номера")],
    ["guests", tr("Гости")],
    ["reservations", tr("Брони")],
    ["services", tr("Услуги")],
    ["maintenance", tr("Заявки")],
    ["reports", tr("Отчёты")],
  ];
  if (role === "Housekeeper") items = [["cleaning", tr("Уборка")], ["maintenance", tr("Заявки")]];
  if (role === "Guest") items = [["guest", tr("Номера")]];

  return (
    <div className="layout">
      <header className="topbar">
        <div className="brand">
          <span className="brand-plate">H</span>
          HotelStay
        </div>

        <nav className="pills">
          {items.map(([id, name]) => (
            <button key={id} className={page === id ? "active" : ""} onClick={() => setPage(id)}>
              {name}
            </button>
          ))}
        </nav>

        <div className="user">
          <button className="logout" onClick={logout}>{tr("Выйти")}</button>
          <LangSwitch />
          <span className="avatar-me">{role ? role[0] : "?"}</span>
        </div>
      </header>

      <main className="content">
        {page === "rooms" && <Rooms role={role} />}
        {page === "guests" && <Guests role={role} />}
        {page === "reservations" && <Reservations role={role} />}
        {page === "cleaning" && <Cleaning />}
        {page === "maintenance" && <Maintenance />}
        {page === "guest" && <GuestRooms />}
        {page === "services" && <Services role={role} />}
        {page === "reports" && <Reports role={role} />}
      </main>
    </div>
  );
}

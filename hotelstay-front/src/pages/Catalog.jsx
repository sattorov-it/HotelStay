import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang, LangSwitch } from "../i18n.jsx";

// Каталог номеров для тех, кто ещё не вошёл
export default function Catalog({ onLogin }) {
  const { tr } = useLang();
  const [types, setTypes] = useState([]);
  const [message, setMessage] = useState("");

  useEffect(() => {
    async function load() {
      const res = await request("GET", "/v1/public/room-types");
      if (res.ok) setTypes(res.data);
      else setMessage(res.message);
    }
    load();
  }, []);

  return (
    <div className="layout">
      <header className="topbar">
        <div className="brand">
          <span className="brand-plate">H</span>
          HotelStay
        </div>
        <div className="user">
          <button className="logout" onClick={onLogin}>{tr("Войти")}</button>
          <LangSwitch />
        </div>
      </header>

      <main className="content">
        <h2>{tr("Номера и цены")}</h2>
        <p className="hint">{tr("Чтобы забронировать номер, войдите или зарегистрируйтесь как гость.")}</p>
        {message && <p className="message">{message}</p>}
        {types.length === 0 && !message && <p className="empty">{tr("Номеров пока нет.")}</p>}

        <div className="rc-grid">
          {types.map((t) => (
            <div className="rc free" key={t.id}>
              <span className="rc-chip"><i />{tr("Мест: {n}", { n: t.capacity })}</span>
              <div className="rc-num">{t.name}</div>
              <div className="rc-meta">{t.description}</div>
              <div className="rc-guest"><small>{tr("Номеров этого типа: {n}", { n: t.roomsCount })}</small></div>
              <div className="rc-foot">
                <div className="rc-price">{t.basePrice} <small>{tr("за ночь")}</small></div>
                <button className="rc-btn" onClick={onLogin}>{tr("Забронировать")}</button>
              </div>
            </div>
          ))}
        </div>
      </main>
    </div>
  );
}

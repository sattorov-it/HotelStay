import { useEffect, useState } from "react";
import { request } from "../api";
import Stepper from "../Stepper.jsx";
import { useLang } from "../i18n.jsx";

function addDays(days) {
  const d = new Date();
  d.setDate(d.getDate() + days);
  return d.toISOString().slice(0, 10);
}

export default function GuestRooms() {
  const { tr } = useLang();
  const [types, setTypes] = useState([]);
  const [rooms, setRooms] = useState(null);
  const [message, setMessage] = useState("");

  const [checkIn, setCheckIn] = useState(addDays(0));
  const [checkOut, setCheckOut] = useState(addDays(1));
  const [guestsCount, setGuestsCount] = useState(1);

  useEffect(() => {
    async function loadTypes() {
      const res = await request("GET", "/v1/rooms/types");
      if (res.ok) setTypes(res.data);
      else setMessage(res.message);
    }
    loadTypes();
  }, []);

  async function search(e) {
    e.preventDefault();
    setMessage("");
    const res = await request(
      "GET",
      "/v1/rooms/available?checkIn=" + checkIn + "&checkOut=" + checkOut + "&guestsCount=" + guestsCount
    );
    if (res.ok) {
      setRooms(res.data);
    } else {
      setRooms(null);
      setMessage(res.message);
    }
  }

  return (
    <div>
      <h2>{tr("Номера отеля")}</h2>
      {message && <p className="message">{message}</p>}

      <h3>{tr("Типы номеров")}</h3>
      {types.length === 0 && !message && <p className="empty">{tr("Типов номеров пока нет.")}</p>}
      <div className="rooms">
        {types.map((t) => (
          <div className="room" key={t.id}>
            <div className="room-type">{t.name}</div>
            <div className="room-info">{t.description}</div>
            <div className="room-info">{tr("Мест: {n}", { n: t.capacity })}</div>
            <div className="room-number">{tr("{price} за ночь", { price: t.basePrice })}</div>
          </div>
        ))}
      </div>

      <h3>{tr("Свободные номера на даты")}</h3>
      <form className="panel row" onSubmit={search}>
        <input type="date" value={checkIn} onChange={(e) => setCheckIn(e.target.value)} required />
        <input type="date" value={checkOut} onChange={(e) => setCheckOut(e.target.value)} required />
        <Stepper value={guestsCount} onChange={(e) => setGuestsCount(e.target.value)} />
        <button type="submit">{tr("Найти")}</button>
      </form>

      {rooms && rooms.length === 0 && <p className="empty">{tr("На эти даты свободных номеров нет.")}</p>}
      <div className="rooms">
        {rooms &&
          rooms.map((r) => (
            <div className="room" key={r.id}>
              <div className="room-number">{r.roomNumber}</div>
              <div className="room-type">{r.roomTypeName}</div>
              <div className="room-info">{tr("Этаж {floor}, мест: {n}", { floor: r.floor, n: r.capacity })}</div>
              <div className="room-info">{tr("{price} за ночь", { price: r.basePrice })}</div>
            </div>
          ))}
      </div>
    </div>
  );
}

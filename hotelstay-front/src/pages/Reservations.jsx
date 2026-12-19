import { useEffect, useState } from "react";
import { request } from "../api";

const statusNames = {
  Pending: "Ожидает",
  Confirmed: "Подтверждена",
  CheckedIn: "Заселён",
  CheckedOut: "Выехал",
  Cancelled: "Отменена",
  NoShow: "Не приехал",
};

const statusColors = {
  Pending: "gray",
  Confirmed: "info",
  CheckedIn: "ok",
  CheckedOut: "gray",
  Cancelled: "bad",
  NoShow: "warn",
};

export default function Reservations() {
  const [reservations, setReservations] = useState([]);
  const [rooms, setRooms] = useState([]);
  const [guests, setGuests] = useState([]);
  const [message, setMessage] = useState("");

  const [roomId, setRoomId] = useState("");
  const [guestId, setGuestId] = useState("");
  const [checkInDate, setCheckInDate] = useState("");
  const [checkOutDate, setCheckOutDate] = useState("");
  const [guestsCount, setGuestsCount] = useState(1);

  async function load() {
    const res = await request("GET", "/v1/reservations/search?pageNumber=1&pageSize=50");
    if (res.ok) setReservations(res.data.items);
    else setMessage(res.message);

    const roomsRes = await request("GET", "/v1/rooms");
    if (roomsRes.ok) {
      // бронировать можно только активные номера
      const activeRooms = roomsRes.data.filter((r) => r.isActive);
      setRooms(activeRooms);
      if (activeRooms.length > 0 && roomId === "") setRoomId(activeRooms[0].id);
    }

    const guestsRes = await request("GET", "/v1/guests/search?pageNumber=1&pageSize=50");
    if (guestsRes.ok) {
      setGuests(guestsRes.data.items);
      if (guestsRes.data.items.length > 0 && guestId === "") setGuestId(guestsRes.data.items[0].id);
    }
  }

  useEffect(() => {
    load();
  }, []);

  async function addReservation(e) {
    e.preventDefault();
    setMessage("");
    const res = await request("POST", "/v1/reservations", {
      roomId: Number(roomId),
      guestId: Number(guestId),
      checkInDate,
      checkOutDate,
      guestsCount: Number(guestsCount),
    });
    if (res.ok) {
      load();
    } else {
      setMessage(res.message);
    }
  }

  async function changeStatus(id, status) {
    setMessage("");
    const res = await request("PUT", "/v1/reservations/" + id + "/status", { status });
    if (res.ok) load();
    else setMessage(res.message);
  }

  async function markNoShow(id) {
    setMessage("");
    const res = await request("PUT", "/v1/reservations/" + id + "/no-show");
    if (res.ok) load();
    else setMessage(res.message);
  }

  async function pay(id, method) {
    const amount = window.prompt("Сумма оплаты");
    if (!amount) return;
    setMessage("");
    const res = await request("POST", "/v1/reservations/" + id + "/payments", {
      amount: Number(amount),
      method,
    });
    if (res.ok) load();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>Брони</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={addReservation}>
        <select value={roomId} onChange={(e) => setRoomId(e.target.value)}>
          {rooms.map((r) => (
            <option key={r.id} value={r.id}>Номер {r.roomNumber}</option>
          ))}
        </select>
        <select value={guestId} onChange={(e) => setGuestId(e.target.value)}>
          {guests.map((g) => (
            <option key={g.id} value={g.id}>{g.fullName}</option>
          ))}
        </select>
        <input type="date" value={checkInDate} onChange={(e) => setCheckInDate(e.target.value)} required />
        <input type="date" value={checkOutDate} onChange={(e) => setCheckOutDate(e.target.value)} required />
        <input type="number" min="1" value={guestsCount} onChange={(e) => setGuestsCount(e.target.value)} />
        <button type="submit">Забронировать</button>
      </form>

      {reservations.length === 0 && !message && (
        <p className="empty">Броней пока нет. Создайте первую в форме выше.</p>
      )}

      <div className="panel table-wrap">
      <table>
        <thead>
          <tr>
            <th>№</th>
            <th>Номер</th>
            <th>Гость</th>
            <th>Заезд</th>
            <th>Выезд</th>
            <th>Статус</th>
            <th>Сумма</th>
            <th>Действия</th>
          </tr>
        </thead>
        <tbody>
          {reservations.map((r) => (
            <tr key={r.id}>
              <td>{r.id}</td>
              <td>{r.roomNumber}</td>
              <td>{r.guestName}</td>
              <td>{r.checkInDate.slice(0, 10)}</td>
              <td>{r.checkOutDate.slice(0, 10)}</td>
              <td><span className={"pill " + statusColors[r.status]}>{statusNames[r.status] || r.status}</span></td>
              <td>{r.totalAmount}</td>
              <td>
                {r.status === "Pending" && (
                  <>
                    <button onClick={() => changeStatus(r.id, "Confirmed")}>Подтвердить</button>{" "}
                    <button onClick={() => changeStatus(r.id, "Cancelled")}>Отменить</button>
                  </>
                )}
                {r.status === "Confirmed" && (
                  <>
                    <button onClick={() => changeStatus(r.id, "CheckedIn")}>Заселить</button>{" "}
                    <button onClick={() => pay(r.id, "Cash")}>Оплата нал.</button>{" "}
                    <button onClick={() => pay(r.id, "Card")}>Оплата картой</button>{" "}
                    <button onClick={() => markNoShow(r.id)}>Не приехал</button>{" "}
                    <button onClick={() => changeStatus(r.id, "Cancelled")}>Отменить</button>
                  </>
                )}
                {r.status === "CheckedIn" && (
                  <>
                    <button onClick={() => pay(r.id, "Cash")}>Оплата нал.</button>{" "}
                    <button onClick={() => pay(r.id, "Card")}>Оплата картой</button>{" "}
                    <button onClick={() => changeStatus(r.id, "CheckedOut")}>Выселить</button>
                  </>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
      </div>
    </div>
  );
}

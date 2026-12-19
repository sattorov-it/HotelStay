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
    const res = await request("GET", "/v1/reservations/search?pageNumber=1&pageSize=100");
    if (res.ok) setReservations(res.data.items);
    else setMessage(res.message);

    const roomsRes = await request("GET", "/v1/rooms");
    if (roomsRes.ok) {
      setRooms(roomsRes.data);
      if (roomsRes.data.length > 0) setRoomId(roomsRes.data[0].id);
    }

    const guestsRes = await request("GET", "/v1/guests/search?pageNumber=1&pageSize=100");
    if (guestsRes.ok) {
      setGuests(guestsRes.data.items);
      if (guestsRes.data.items.length > 0) setGuestId(guestsRes.data.items[0].id);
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
            </tr>
          ))}
        </tbody>
      </table>
      </div>
    </div>
  );
}

import { useEffect, useState } from "react";
import { request } from "../api";
import ReservationDetails from "./ReservationDetails.jsx";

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

export default function Reservations({ role }) {
  const [reservations, setReservations] = useState([]);
  const [rooms, setRooms] = useState([]);
  const [guests, setGuests] = useState([]);
  const [message, setMessage] = useState("");

  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [statusFilter, setStatusFilter] = useState("");
  const [selectedId, setSelectedId] = useState(null);

  const [roomId, setRoomId] = useState("");
  const [guestId, setGuestId] = useState("");
  const [guestSearch, setGuestSearch] = useState("");
  const [checkInDate, setCheckInDate] = useState("");
  const [checkOutDate, setCheckOutDate] = useState("");
  const [guestsCount, setGuestsCount] = useState(1);
  const [priceInfo, setPriceInfo] = useState("");

  async function loadReservations() {
    let url = "/v1/reservations/search?pageNumber=" + page + "&pageSize=10";
    if (statusFilter) url += "&status=" + statusFilter;
    const res = await request("GET", url);
    if (res.ok) {
      setReservations(res.data.items);
      setTotalPages(Math.max(1, res.data.totalPages));
    } else {
      setMessage(res.message);
    }
  }

  async function loadRooms() {
    const res = await request("GET", "/v1/rooms");
    if (res.ok) {
      // бронировать можно только активные номера
      const activeRooms = res.data.filter((r) => r.isActive);
      setRooms(activeRooms);
      if (activeRooms.length > 0 && roomId === "") setRoomId(activeRooms[0].id);
    }
  }

  async function loadGuests() {
    const res = await request(
      "GET",
      "/v1/guests/search?pageNumber=1&pageSize=50&name=" + encodeURIComponent(guestSearch)
    );
    if (res.ok) {
      setGuests(res.data.items);
      if (res.data.items.length > 0) setGuestId(res.data.items[0].id);
    }
  }

  useEffect(() => {
    loadReservations();
  }, [page, statusFilter]);

  useEffect(() => {
    loadRooms();
  }, []);

  useEffect(() => {
    loadGuests();
  }, [guestSearch]);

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
      setPriceInfo("");
      loadReservations();
    } else {
      setMessage(res.message);
    }
  }

  async function calculate() {
    setMessage("");
    setPriceInfo("");
    const res = await request("POST", "/v1/reservations/calculate", {
      roomId: Number(roomId),
      checkInDate,
      checkOutDate,
    });
    if (res.ok) {
      setPriceInfo(
        "Ночей: " + res.data.nights + ", всего: " + res.data.totalAmount +
          (res.data.isAvailable ? ", номер свободен" : ", номер занят на эти даты")
      );
    } else {
      setMessage(res.message);
    }
  }

  async function changeStatus(id, status) {
    setMessage("");
    const res = await request("PUT", "/v1/reservations/" + id + "/status", { status });
    if (res.ok) loadReservations();
    else setMessage(res.message);
  }

  async function markNoShow(id) {
    setMessage("");
    const res = await request("PUT", "/v1/reservations/" + id + "/no-show");
    if (res.ok) loadReservations();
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
    if (res.ok) loadReservations();
    else setMessage(res.message);
  }

  async function remove(id) {
    if (!window.confirm("Удалить бронь?")) return;
    setMessage("");
    const res = await request("DELETE", "/v1/reservations/" + id);
    if (res.ok) loadReservations();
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
        <input
          placeholder="Поиск гостя по имени"
          value={guestSearch}
          onChange={(e) => setGuestSearch(e.target.value)}
        />
        <select value={guestId} onChange={(e) => setGuestId(e.target.value)}>
          {guests.map((g) => (
            <option key={g.id} value={g.id}>{g.fullName}</option>
          ))}
        </select>
        <input type="date" value={checkInDate} onChange={(e) => setCheckInDate(e.target.value)} required />
        <input type="date" value={checkOutDate} onChange={(e) => setCheckOutDate(e.target.value)} required />
        <input type="number" min="1" value={guestsCount} onChange={(e) => setGuestsCount(e.target.value)} />
        <button type="button" onClick={calculate}>Рассчитать цену</button>
        <button type="submit">Забронировать</button>
      </form>
      {priceInfo && <p>{priceInfo}</p>}

      {selectedId && (
        <ReservationDetails
          key={selectedId}
          id={selectedId}
          rooms={rooms}
          onChanged={loadReservations}
          onClose={() => setSelectedId(null)}
        />
      )}

      <div className="panel row">
        <select
          value={statusFilter}
          onChange={(e) => {
            setStatusFilter(e.target.value);
            setPage(1);
          }}
        >
          <option value="">Все статусы</option>
          {Object.keys(statusNames).map((s) => (
            <option key={s} value={s}>{statusNames[s]}</option>
          ))}
        </select>
        <button disabled={page <= 1} onClick={() => setPage(page - 1)}>Назад</button>
        <span>Страница {page} из {totalPages}</span>
        <button disabled={page >= totalPages} onClick={() => setPage(page + 1)}>Вперёд</button>
      </div>

      {reservations.length === 0 && !message && (
        <p className="empty">Броней нет.</p>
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
                <button onClick={() => setSelectedId(r.id)}>Подробнее</button>{" "}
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
                {role === "Admin" && (r.status === "Pending" || r.status === "Cancelled") && (
                  <>{" "}<button onClick={() => remove(r.id)}>Удалить</button></>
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

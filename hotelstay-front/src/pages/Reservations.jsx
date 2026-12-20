import { useEffect, useState } from "react";
import { request } from "../api";
import ReservationDetails from "./ReservationDetails.jsx";
import { useLang, fmtDate } from "../i18n.jsx";
import Select from "../Select.jsx";
import Stepper from "../Stepper.jsx";

const statusKeys = ["Pending", "Confirmed", "CheckedIn", "CheckedOut", "Cancelled", "NoShow"];

const statusColors = {
  Pending: "gray",
  Confirmed: "info",
  CheckedIn: "ok",
  CheckedOut: "gray",
  Cancelled: "bad",
  NoShow: "warn",
};

export default function Reservations({ role }) {
  const { tr, st } = useLang();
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

  // долги по броням: reservationId -> { debt, paidAmount }. Оплату вносит сам гость, сотрудник только смотрит
  const [debts, setDebts] = useState({});

  async function loadReservations() {
    let url = "/v1/reservations/search?pageNumber=" + page + "&pageSize=10";
    if (statusFilter) url += "&status=" + statusFilter;
    const debtRes = await request("GET", "/v1/reservations/debtors");
    if (debtRes.ok) {
      const map = {};
      debtRes.data.forEach((d) => (map[d.reservationId] = d));
      setDebts(map);
    }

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
    const error = checkForm(true);
    if (error) {
      setMessage(error);
      return;
    }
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

  // проверка формы до отправки на сервер, чтобы ошибки были на выбранном языке
  function checkForm(needGuest) {
    if (!roomId || (needGuest && !guestId)) return tr("Выберите номер и гостя");
    if (!checkInDate || !checkOutDate) return tr("Укажите даты заезда и выезда");
    if (checkOutDate <= checkInDate) return tr("Выезд должен быть позже заезда");
    return "";
  }

  async function calculate() {
    setMessage("");
    setPriceInfo("");
    const error = checkForm(false);
    if (error) {
      setMessage(error);
      return;
    }
    const res = await request("POST", "/v1/reservations/calculate", {
      roomId: Number(roomId),
      checkInDate,
      checkOutDate,
    });
    if (res.ok) {
      setPriceInfo(
        tr("Ночей: {nights}, всего: {total}", { nights: res.data.nights, total: res.data.totalAmount }) +
          (res.data.isAvailable ? tr(", номер свободен") : tr(", номер занят на эти даты"))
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

  async function remove(id) {
    if (!window.confirm(tr("Удалить бронь?"))) return;
    setMessage("");
    const res = await request("DELETE", "/v1/reservations/" + id);
    if (res.ok) loadReservations();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>{tr("Брони")}</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row one-line" onSubmit={addReservation}>
        <label className="field">
          <span>{tr("Номер")}</span>
          <Select value={roomId} onChange={(e) => setRoomId(e.target.value)}>
            {rooms.map((r) => (
              <option key={r.id} value={r.id}>{tr("Номер {n}", { n: r.roomNumber })}</option>
            ))}
          </Select>
        </label>
        <label className="field wide">
          <span>{tr("Поиск гостя")}</span>
          <input
            placeholder={tr("Поиск гостя по имени")}
            value={guestSearch}
            onChange={(e) => setGuestSearch(e.target.value)}
          />
        </label>
        <label className="field wide">
          <span>{tr("Гость")}</span>
          <Select value={guestId} onChange={(e) => setGuestId(e.target.value)}>
            {guests.map((g) => (
              <option key={g.id} value={g.id}>{g.fullName}</option>
            ))}
          </Select>
        </label>
        <label className="field">
          <span>{tr("Заезд")}</span>
          <input type="date" value={checkInDate} onChange={(e) => setCheckInDate(e.target.value)} />
        </label>
        <label className="field">
          <span>{tr("Выезд")}</span>
          <input type="date" value={checkOutDate} onChange={(e) => setCheckOutDate(e.target.value)} />
        </label>
        <label className="field">
          <span>{tr("Гостей")}</span>
          <Stepper value={guestsCount} onChange={(e) => setGuestsCount(e.target.value)} />
        </label>
        <button type="button" onClick={calculate}>{tr("Рассчитать цену")}</button>
        <button type="submit">{tr("Забронировать")}</button>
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
        <Select
          value={statusFilter}
          onChange={(e) => {
            setStatusFilter(e.target.value);
            setPage(1);
          }}
        >
          <option value="">{tr("Все статусы")}</option>
          {statusKeys.map((s) => (
            <option key={s} value={s}>{st(s)}</option>
          ))}
        </Select>
        <button disabled={page <= 1} onClick={() => setPage(page - 1)}>{tr("Назад")}</button>
        <span>{tr("Страница {page} из {total}", { page, total: totalPages })}</span>
        <button disabled={page >= totalPages} onClick={() => setPage(page + 1)}>{tr("Вперёд")}</button>
      </div>

      {reservations.length === 0 && !message && (
        <p className="empty">{tr("Броней нет.")}</p>
      )}

      <div className="cards">
        {reservations.map((r) => (
          <div className={"res-card tone-" + statusColors[r.status]} key={r.id}>
            <div className="res-room">{r.roomNumber}</div>
            <div className="res-guest">
              <b>{r.guestName}</b>
              <span>{tr("Бронь №{id}", { id: r.id })}</span>
            </div>
            <div className="res-dates">
              {fmtDate(r.checkInDate)} – {fmtDate(r.checkOutDate)}
            </div>
            <div className="res-status">
              <span className={"pill " + statusColors[r.status]}>{st(r.status)}</span>
              {debts[r.id] && (
                <span className="pill bad pay-pill">{tr("Долг: {sum}", { sum: debts[r.id].debt })}</span>
              )}
              {!debts[r.id] && ["Confirmed", "CheckedIn", "CheckedOut"].includes(r.status) && (
                <span className="pill ok pay-pill">{tr("Оплачено")}</span>
              )}
            </div>
            <div className="res-amount">{r.totalAmount}</div>
            <div className="res-actions">
              <button onClick={() => setSelectedId(r.id)}>{tr("Подробнее")}</button>
              {r.status === "Pending" && (
                <>
                  <button className="main" onClick={() => changeStatus(r.id, "Confirmed")}>{tr("Подтвердить")}</button>
                  <button onClick={() => changeStatus(r.id, "Cancelled")}>{tr("Отменить")}</button>
                </>
              )}
              {r.status === "Confirmed" && (
                <>
                  <button className="main" onClick={() => changeStatus(r.id, "CheckedIn")}>{tr("Заселить")}</button>
                  <button onClick={() => markNoShow(r.id)}>{tr("Не приехал")}</button>
                  <button onClick={() => changeStatus(r.id, "Cancelled")}>{tr("Отменить")}</button>
                </>
              )}
              {r.status === "CheckedIn" && (
                <>
                  <button className="main" onClick={() => changeStatus(r.id, "CheckedOut")}>{tr("Выселить")}</button>
                </>
              )}
              {role === "Admin" && (r.status === "Pending" || r.status === "Cancelled") && (
                <button onClick={() => remove(r.id)}>{tr("Удалить")}</button>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

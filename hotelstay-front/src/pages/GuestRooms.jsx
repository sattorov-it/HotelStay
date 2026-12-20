import { useEffect, useState } from "react";
import { request } from "../api";
import Stepper from "../Stepper.jsx";
import Select from "../Select.jsx";
import { useLang, fmtDate, isoDate } from "../i18n.jsx";

function addDays(days) {
  const d = new Date();
  d.setDate(d.getDate() + days);
  return isoDate(d);
}

const toneByStatus = { Pending: "gray", Confirmed: "info", CheckedIn: "ok", CheckedOut: "gray", Cancelled: "bad", NoShow: "warn" };

export default function GuestRooms() {
  const { tr, st } = useLang();
  const [types, setTypes] = useState([]);
  const [rooms, setRooms] = useState(null);
  const [message, setMessage] = useState("");

  const [checkIn, setCheckIn] = useState(addDays(0));
  const [checkOut, setCheckOut] = useState(addDays(1));
  const [guestsCount, setGuestsCount] = useState(1);

  const [myReservations, setMyReservations] = useState([]);
  const [services, setServices] = useState([]);
  const [qty, setQty] = useState({}); // serviceId -> количество
  const [targetId, setTargetId] = useState(""); // в какую заселённую бронь заказываем
  const [info, setInfo] = useState("");
  const [invoices, setInvoices] = useState({}); // reservationId -> счёт (оплачено и долг)

  async function loadMine() {
    const res = await request("GET", "/v1/my/reservations");
    if (res.ok) {
      setMyReservations(res.data);

      // для заселённых броней берём счёт: сколько оплачено и какой долг
      const map = {};
      for (const r of res.data) {
        if (r.status === "CheckedIn") {
          const inv = await request("GET", "/v1/my/reservations/" + r.id + "/invoice");
          if (inv.ok) map[r.id] = inv.data;
        }
      }
      setInvoices(map);
    }
  }

  async function pay(id, method) {
    const amount = window.prompt(tr("Сумма оплаты"), invoices[id] ? invoices[id].debt : "");
    if (!amount) return;
    setMessage("");
    setInfo("");
    const res = await request("POST", "/v1/my/reservations/" + id + "/payments", {
      amount: Number(amount),
      method,
    });
    if (res.ok) {
      setInfo(tr("Оплата принята."));
      loadMine();
    } else {
      setMessage(res.message);
    }
  }

  useEffect(() => {
    async function loadAll() {
      const res = await request("GET", "/v1/rooms/types");
      if (res.ok) setTypes(res.data);
      else setMessage(res.message);

      const list = await request("GET", "/v1/my/services");
      if (list.ok) {
        setServices(list.data);
      }
      loadMine();
    }
    loadAll();
  }, []);

  // сколько ночей между датами
  function nights() {
    return Math.round((new Date(checkOut) - new Date(checkIn)) / 86400000);
  }

  async function book(room) {
    setMessage("");
    setInfo("");
    if (!checkIn || !checkOut) {
      setMessage(tr("Укажите даты заезда и выезда"));
      return;
    }
    if (checkOut <= checkIn) {
      setMessage(tr("Выезд должен быть позже заезда"));
      return;
    }
    const res = await request("POST", "/v1/my/reservations", {
      roomId: room.id,
      checkInDate: checkIn,
      checkOutDate: checkOut,
      guestsCount: Number(guestsCount),
    });
    if (res.ok) {
      setInfo(tr("Заявка отправлена. Сотрудник отеля подтвердит бронь."));
      setRooms(null);
      loadMine();
    } else {
      setMessage(res.message);
    }
  }

  async function cancel(id) {
    if (!window.confirm(tr("Отменить бронь?"))) return;
    setMessage("");
    setInfo("");
    const res = await request("PUT", "/v1/my/reservations/" + id + "/cancel");
    if (res.ok) loadMine();
    else setMessage(res.message);
  }

  // заселённые брони: только в них можно заказывать услуги
  const stayed = myReservations.filter((r) => r.status === "CheckedIn");
  const target = stayed.find((r) => String(r.id) === String(targetId)) || stayed[0];

  async function orderService(service) {
    if (!target) return;
    setMessage("");
    setInfo("");
    const res = await request("POST", "/v1/my/reservations/" + target.id + "/services", {
      serviceId: service.id,
      quantity: Number(qty[service.id] || 1),
    });
    if (res.ok) {
      setInfo(tr("Услуга заказана."));
      loadMine();
    } else {
      setMessage(res.message);
    }
  }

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
      {info && <p className="success">{info}</p>}

      <h3>{tr("Мои брони")}</h3>
      {myReservations.length === 0 && <p className="empty">{tr("У вас пока нет броней.")}</p>}
      <div className="cards">
        {myReservations.map((r) => (
          <div className={"res-card tone-" + (toneByStatus[r.status] || "gray")} key={r.id}>
            <div className="res-room">{r.roomNumber}</div>
            <div className="res-guest">
              <b>{tr("Бронь №{id}", { id: r.id })}</b>
              <span>{fmtDate(r.checkInDate)} – {fmtDate(r.checkOutDate)}</span>
            </div>
            <div className="res-status">
              <span className="pill gray">{st(r.status)}</span>
            </div>
            <div className="res-amount">{r.totalAmount}</div>
            <div className="res-actions">
              {(r.status === "Pending" || r.status === "Confirmed") && (
                <button onClick={() => cancel(r.id)}>{tr("Отменить")}</button>
              )}
              {r.status === "CheckedIn" && invoices[r.id] && (
                <div className="pay-box">
                  <span>
                    {tr("Оплачено {paid} из {total}", { paid: invoices[r.id].paidAmount, total: invoices[r.id].totalAmount })}
                  </span>
                  {invoices[r.id].debt > 0 ? (
                    <>
                      <span className="pill bad">{tr("Долг: {sum}", { sum: invoices[r.id].debt })}</span>
                      <button className="main" onClick={() => pay(r.id, "Card")}>{tr("Оплатить картой")}</button>
                      <button onClick={() => pay(r.id, "Cash")}>{tr("Оплатить наличными")}</button>
                    </>
                  ) : (
                    <span className="pill ok">{tr("Оплачено")}</span>
                  )}
                </div>
              )}
              {(r.status === "Pending" || r.status === "Confirmed") && (
                <span className="hint">{tr("Услуги можно заказать после заселения.")}</span>
              )}
            </div>
          </div>
        ))}
      </div>

      <h3>{tr("Услуги отеля")}</h3>
      {stayed.length === 0 && <p className="hint">{tr("Услуги можно заказать после заселения.")}</p>}
      {stayed.length > 1 && (
        <div className="legend">
          <label className="field">
            <span>{tr("Заказать в брони")}</span>
            <Select value={target ? target.id : ""} onChange={(e) => setTargetId(e.target.value)}>
              {stayed.map((r) => (
                <option key={r.id} value={r.id}>{tr("Номер {n}", { n: r.roomNumber })}</option>
              ))}
            </Select>
          </label>
        </div>
      )}
      {services.length === 0 && <p className="empty">{tr("Услуг нет.")}</p>}
      <div className="rooms">
        {services.map((s) => (
          <div className="room" key={s.id}>
            <div className="room-type">{s.name}</div>
            <div className="room-price">{s.price}</div>
            <Stepper value={qty[s.id] || 1} onChange={(e) => setQty({ ...qty, [s.id]: e.target.value })} />
            <button className="main" disabled={!target} onClick={() => orderService(s)}>{tr("Заказать")}</button>
          </div>
        ))}
      </div>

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
              <div className="room-price">
                {tr("Итого: {total} за {nights} ноч.", { total: r.basePrice * nights(), nights: nights() })}
              </div>
              <button className="main" onClick={() => book(r)}>{tr("Забронировать")}</button>
            </div>
          ))}
      </div>
    </div>
  );
}

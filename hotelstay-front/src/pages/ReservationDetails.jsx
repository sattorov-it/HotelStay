import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang } from "../i18n.jsx";
import Select from "../Select.jsx";
import Stepper from "../Stepper.jsx";

export default function ReservationDetails({ id, rooms, onChanged, onClose }) {
  const { tr, st } = useLang();
  const [r, setR] = useState(null);
  const [invoice, setInvoice] = useState(null);
  const [history, setHistory] = useState([]);
  const [services, setServices] = useState([]);
  const [message, setMessage] = useState("");

  const [serviceId, setServiceId] = useState("");
  const [quantity, setQuantity] = useState(1);
  const [newIn, setNewIn] = useState("");
  const [newOut, setNewOut] = useState("");
  const [newRoomId, setNewRoomId] = useState("");

  async function load() {
    const res = await request("GET", "/v1/reservations/" + id);
    if (!res.ok) {
      setMessage(res.message);
      return;
    }
    setR(res.data);
    setNewIn(res.data.checkInDate.slice(0, 10));
    setNewOut(res.data.checkOutDate.slice(0, 10));

    // счёт есть только у CheckedIn и CheckedOut
    if (res.data.status === "CheckedIn" || res.data.status === "CheckedOut") {
      const inv = await request("GET", "/v1/reservations/" + id + "/invoice");
      setInvoice(inv.ok ? inv.data : null);
    } else {
      setInvoice(null);
    }

    const hist = await request("GET", "/v1/reservations/" + id + "/history");
    if (hist.ok) setHistory(hist.data);
  }

  async function loadServices() {
    const res = await request("GET", "/v1/services");
    if (res.ok) {
      const active = res.data.filter((s) => s.isActive);
      setServices(active);
      if (active.length > 0) setServiceId(active[0].id);
    }
  }

  useEffect(() => {
    load();
    loadServices();
  }, [id]);

  // одна функция для всех действий над бронью
  async function act(method, url, body) {
    setMessage("");
    const res = await request(method, "/v1/reservations/" + id + url, body);
    setMessage(res.message);
    if (res.ok) {
      load();
      onChanged();
    }
  }

  function changeQuantity(line) {
    const value = window.prompt(tr("Новое количество"), line.quantity);
    if (!value) return;
    act("PUT", "/services/" + line.id, { quantity: Number(value) });
  }

  if (!r) {
    return (
      <div className="panel">
        {message ? <p className="message">{message}</p> : <p>{tr("Загрузка...")}</p>}
      </div>
    );
  }

  const canEditDates = r.status === "Pending" || r.status === "Confirmed" || r.status === "CheckedIn";
  const canChangeRoom = r.status === "Pending" || r.status === "Confirmed";

  return (
    <div className="panel">
      <h3>
        {tr("Бронь №{id}: номер {room}, {guest}", { id: r.id, room: r.roomNumber, guest: r.guestName })}
      </h3>
      <p>
        {tr("Статус: {status}. Сумма: {total}. Цена за ночь: {price}.", { status: st(r.status), total: r.totalAmount, price: r.nightPrice })}
      </p>
      {message && <p className="message">{message}</p>}

      <h4>{tr("Услуги")}</h4>
      {r.services.length === 0 && <p className="empty">{tr("Услуг нет.")}</p>}
      {r.services.length > 0 && (
        <table>
          <thead>
            <tr>
              <th>{tr("Услуга")}</th>
              <th>{tr("Кол-во")}</th>
              <th>{tr("Цена")}</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {r.services.map((s) => (
              <tr key={s.id}>
                <td>{s.serviceName}</td>
                <td>{s.quantity}</td>
                <td>{s.price}</td>
                <td>
                  {r.status === "CheckedIn" && (
                    <>
                      <button onClick={() => changeQuantity(s)}>{tr("Изменить")}</button>{" "}
                      <button onClick={() => act("DELETE", "/services/" + s.id)}>{tr("Убрать")}</button>
                    </>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {r.status === "CheckedIn" && (
        <form
          className="row"
          onSubmit={(e) => {
            e.preventDefault();
            act("POST", "/services", { serviceId: Number(serviceId), quantity: Number(quantity) });
          }}
        >
          <Select value={serviceId} onChange={(e) => setServiceId(e.target.value)}>
            {services.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name} ({s.price})
              </option>
            ))}
          </Select>
          <Stepper value={quantity} onChange={(e) => setQuantity(e.target.value)} />
          <button type="submit">{tr("Добавить услугу")}</button>
        </form>
      )}

      {canEditDates && (
        <>
          <h4>{tr("Даты")}</h4>
          <form
            className="row"
            onSubmit={(e) => {
              e.preventDefault();
              act("PUT", "/dates", { checkInDate: newIn, checkOutDate: newOut });
            }}
          >
            <input type="date" value={newIn} onChange={(e) => setNewIn(e.target.value)} required />
            <input type="date" value={newOut} onChange={(e) => setNewOut(e.target.value)} required />
            <button type="submit">{tr("Изменить даты")}</button>
          </form>
        </>
      )}

      {canChangeRoom && (
        <>
          <h4>{tr("Переселить в другой номер")}</h4>
          <form
            className="row"
            onSubmit={(e) => {
              e.preventDefault();
              act("PUT", "/room", { roomId: Number(newRoomId) });
            }}
          >
            <Select value={newRoomId} onChange={(e) => setNewRoomId(e.target.value)} required>
              <option value="">{tr("Выберите номер")}</option>
              {rooms.map((room) => (
                <option key={room.id} value={room.id}>
                  {tr("Номер {n}", { n: room.roomNumber })}
                </option>
              ))}
            </Select>
            <button type="submit">{tr("Переселить")}</button>
          </form>
        </>
      )}

      {invoice && (
        <>
          <h4>{tr("Счёт")}</h4>
          <p>
            {tr("Проживание: {nights} ноч. x {price} = {rooms}. Услуги: {services}. Всего: {total}. Оплачено: {paid}. Долг: {debt}.", {
              nights: invoice.nights, price: invoice.nightPrice, rooms: invoice.roomsAmount, services: invoice.servicesAmount,
              total: invoice.totalAmount, paid: invoice.paidAmount, debt: invoice.debt,
            })}
          </p>
        </>
      )}

      <h4>{tr("История статусов")}</h4>
      {history.map((h, i) => (
        <div key={i}>
          {st(h.status)}: {h.changedBy}, {h.changedAt.slice(0, 16).replace("T", " ")}
        </div>
      ))}

      <p>
        <button onClick={onClose}>{tr("Закрыть")}</button>
      </p>
    </div>
  );
}

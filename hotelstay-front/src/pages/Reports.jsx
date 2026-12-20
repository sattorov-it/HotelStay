import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang } from "../i18n.jsx";
import Select from "../Select.jsx";

function today() {
  return new Date().toISOString().slice(0, 10);
}

export default function Reports({ role }) {
  const { tr, st } = useLang();
  const [message, setMessage] = useState("");
  const [date, setDate] = useState(today());

  const [occupancy, setOccupancy] = useState(null);
  const [arrivals, setArrivals] = useState([]);
  const [departures, setDepartures] = useState([]);
  const [statuses, setStatuses] = useState([]);
  const [debtors, setDebtors] = useState([]);
  const [types, setTypes] = useState([]);

  const [from, setFrom] = useState(today());
  const [to, setTo] = useState(today());
  const [revenue, setRevenue] = useState(null);
  const [popular, setPopular] = useState([]);

  const [phone, setPhone] = useState("");
  const [newRole, setNewRole] = useState("Manager");
  const [roleMessage, setRoleMessage] = useState("");

  // всё, что зависит от выбранной даты
  async function loadDay() {
    setMessage("");
    const occ = await request("GET", "/v1/reservations/occupancy?date=" + date);
    if (occ.ok) setOccupancy(occ.data);
    else setMessage(occ.message);

    const arr = await request("GET", "/v1/reservations/arrivals?date=" + date);
    if (arr.ok) setArrivals(arr.data);

    const dep = await request("GET", "/v1/reservations/departures?date=" + date);
    if (dep.ok) setDepartures(dep.data);

    const stat = await request("GET", "/v1/rooms/statuses?date=" + date);
    if (stat.ok) setStatuses(stat.data);
  }

  async function loadOther() {
    const deb = await request("GET", "/v1/reservations/debtors");
    if (deb.ok) setDebtors(deb.data);

    const t = await request("GET", "/v1/rooms/types");
    if (t.ok) setTypes(t.data);
  }

  useEffect(() => {
    loadDay();
  }, [date]);

  useEffect(() => {
    loadOther();
  }, []);

  async function loadRevenue(e) {
    e.preventDefault();
    setMessage("");
    const res = await request("GET", "/v1/reservations/revenue?from=" + from + "&to=" + to);
    if (res.ok) setRevenue(res.data);
    else setMessage(res.message);

    const pop = await request("GET", "/v1/services/popular?from=" + from + "&to=" + to);
    if (pop.ok) setPopular(pop.data);
  }

  async function changeTypePrice(t) {
    const value = window.prompt(tr("Новая цена за ночь для {name}", { name: t.name }), t.basePrice);
    if (!value) return;
    setMessage("");
    const res = await request("PUT", "/v1/rooms/types/" + t.id, {
      name: t.name,
      description: t.description,
      basePrice: Number(value),
      capacity: t.capacity,
    });
    if (res.ok) loadOther();
    else setMessage(res.message);
  }

  async function assignRole(e) {
    e.preventDefault();
    const res = await request("POST", "/auth/assign-role", { phone, role: newRole });
    setRoleMessage(res.message);
  }

  return (
    <div>
      <h2>{tr("Отчёты")}</h2>
      {message && <p className="message">{message}</p>}

      <div className="panel row">
        <input type="date" value={date} onChange={(e) => setDate(e.target.value)} />
      </div>

      {occupancy && (
        <p>
          {tr("Загрузка на {date}: занято {busy} из {all} номеров ({percent}%)", {
            date, busy: occupancy.occupiedRooms, all: occupancy.totalRooms, percent: occupancy.occupancyPercent,
          })}
        </p>
      )}

      <h3>{tr("Заезды на {date}", { date })}</h3>
      {arrivals.length === 0 && <p className="empty">{tr("Нет.")}</p>}
      {arrivals.map((r) => (
        <div key={r.id}>{tr("Номер {n}", { n: r.roomNumber })}: {r.guestName} ({st(r.status)})</div>
      ))}

      <h3>{tr("Выезды на {date}", { date })}</h3>
      {departures.length === 0 && <p className="empty">{tr("Нет.")}</p>}
      {departures.map((r) => (
        <div key={r.id}>{tr("Номер {n}", { n: r.roomNumber })}: {r.guestName}</div>
      ))}

      <h3>{tr("Состояние номеров на {date}", { date })}</h3>
      <div className="panel table-wrap">
        <table>
          <thead>
            <tr>
              <th>{tr("Номер")}</th>
              <th>{tr("Этаж")}</th>
              <th>{tr("Состояние")}</th>
              <th>{tr("Гость")}</th>
              <th>{tr("Уборка")}</th>
            </tr>
          </thead>
          <tbody>
            {statuses.map((s) => (
              <tr key={s.roomId}>
                <td>{s.roomNumber}</td>
                <td>{s.floor}</td>
                <td>{st(s.status)}</td>
                <td>{s.guestName}</td>
                <td>{s.needsCleaning ? tr("нужна") : ""}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <h3>{tr("Должники")}</h3>
      {debtors.length === 0 && <p className="empty">{tr("Долгов нет.")}</p>}
      {debtors.map((d) => (
        <div key={d.reservationId}>
          {tr("Бронь №{id}, номер {room}, {guest} ({phone}): долг {debt} из {total}", {
            id: d.reservationId, room: d.roomNumber, guest: d.guestName, phone: d.phone, debt: d.debt, total: d.totalAmount,
          })}
        </div>
      ))}

      {role === "Manager" && (
        <>
          <h3>{tr("Выручка и услуги за период")}</h3>
          <form className="panel row" onSubmit={loadRevenue}>
            <input type="date" value={from} onChange={(e) => setFrom(e.target.value)} required />
            <input type="date" value={to} onChange={(e) => setTo(e.target.value)} required />
            <button type="submit">{tr("Показать")}</button>
          </form>
          {revenue && (
            <p>
              {tr("Выселений: {count}. Проживание: {rooms}. Услуги: {services}. Всего: {total}.", {
                count: revenue.totalReservations, rooms: revenue.roomsRevenue, services: revenue.servicesRevenue, total: revenue.totalRevenue,
              })}
            </p>
          )}
          {popular.map((p) => (
            <div key={p.serviceId}>
              {p.name}: {tr("заказано {count}, выручка {sum}", { count: p.totalQuantity, sum: p.revenue })}
            </div>
          ))}
        </>
      )}

      {role === "Admin" && (
        <>
          <h3>{tr("Типы номеров")}</h3>
          {types.map((t) => (
            <div key={t.id}>
              {t.name}: {tr("{price} за ночь, мест: {n}", { price: t.basePrice, n: t.capacity })}{" "}
              <button onClick={() => changeTypePrice(t)}>{tr("Изменить цену")}</button>
            </div>
          ))}

          <h3>{tr("Роль сотрудника")}</h3>
          <form className="panel row" onSubmit={assignRole}>
            <input
              type="tel"
              placeholder={tr("Телефон сотрудника")}
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              required
            />
            <Select value={newRole} onChange={(e) => setNewRole(e.target.value)}>
              <option value="Admin">Admin</option>
              <option value="Manager">Manager</option>
              <option value="Housekeeper">Housekeeper</option>
            </Select>
            <button type="submit">{tr("Назначить")}</button>
          </form>
          {roleMessage && <p className="message">{roleMessage}</p>}
        </>
      )}
    </div>
  );
}

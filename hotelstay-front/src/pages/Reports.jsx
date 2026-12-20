import { useEffect, useState } from "react";
import { request } from "../api";

function today() {
  return new Date().toISOString().slice(0, 10);
}

export default function Reports({ role }) {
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

  const [email, setEmail] = useState("");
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

    const st = await request("GET", "/v1/rooms/statuses?date=" + date);
    if (st.ok) setStatuses(st.data);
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
    const value = window.prompt("Новая цена за ночь для " + t.name, t.basePrice);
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
    const res = await request("POST", "/auth/assign-role", { email, role: newRole });
    setRoleMessage(res.message);
  }

  return (
    <div>
      <h2>Отчёты</h2>
      {message && <p className="message">{message}</p>}

      <div className="panel row">
        <input type="date" value={date} onChange={(e) => setDate(e.target.value)} />
      </div>

      {occupancy && (
        <p>
          Загрузка на {date}: занято {occupancy.occupiedRooms} из {occupancy.totalRooms} номеров (
          {occupancy.occupancyPercent}%)
        </p>
      )}

      <h3>Заезды на {date}</h3>
      {arrivals.length === 0 && <p className="empty">Нет.</p>}
      {arrivals.map((r) => (
        <div key={r.id}>Номер {r.roomNumber}: {r.guestName} ({r.status})</div>
      ))}

      <h3>Выезды на {date}</h3>
      {departures.length === 0 && <p className="empty">Нет.</p>}
      {departures.map((r) => (
        <div key={r.id}>Номер {r.roomNumber}: {r.guestName}</div>
      ))}

      <h3>Состояние номеров на {date}</h3>
      <div className="panel table-wrap">
        <table>
          <thead>
            <tr>
              <th>Номер</th>
              <th>Этаж</th>
              <th>Состояние</th>
              <th>Гость</th>
              <th>Уборка</th>
            </tr>
          </thead>
          <tbody>
            {statuses.map((s) => (
              <tr key={s.roomId}>
                <td>{s.roomNumber}</td>
                <td>{s.floor}</td>
                <td>{s.status}</td>
                <td>{s.guestName}</td>
                <td>{s.needsCleaning ? "нужна" : ""}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <h3>Должники</h3>
      {debtors.length === 0 && <p className="empty">Долгов нет.</p>}
      {debtors.map((d) => (
        <div key={d.reservationId}>
          Бронь №{d.reservationId}, номер {d.roomNumber}, {d.guestName} ({d.phone}): долг {d.debt} из {d.totalAmount}
        </div>
      ))}

      {role === "Manager" && (
        <>
          <h3>Выручка и услуги за период</h3>
          <form className="panel row" onSubmit={loadRevenue}>
            <input type="date" value={from} onChange={(e) => setFrom(e.target.value)} required />
            <input type="date" value={to} onChange={(e) => setTo(e.target.value)} required />
            <button type="submit">Показать</button>
          </form>
          {revenue && (
            <p>
              Выселений: {revenue.totalReservations}. Проживание: {revenue.roomsRevenue}. Услуги:{" "}
              {revenue.servicesRevenue}. Всего: {revenue.totalRevenue}.
            </p>
          )}
          {popular.map((p) => (
            <div key={p.serviceId}>
              {p.name}: заказано {p.totalQuantity}, выручка {p.revenue}
            </div>
          ))}
        </>
      )}

      {role === "Admin" && (
        <>
          <h3>Типы номеров</h3>
          {types.map((t) => (
            <div key={t.id}>
              {t.name}: {t.basePrice} за ночь, мест: {t.capacity}{" "}
              <button onClick={() => changeTypePrice(t)}>Изменить цену</button>
            </div>
          ))}

          <h3>Роль сотрудника</h3>
          <form className="panel row" onSubmit={assignRole}>
            <input
              type="email"
              placeholder="Email сотрудника"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
            <select value={newRole} onChange={(e) => setNewRole(e.target.value)}>
              <option value="Admin">Admin</option>
              <option value="Manager">Manager</option>
              <option value="Housekeeper">Housekeeper</option>
            </select>
            <button type="submit">Назначить</button>
          </form>
          {roleMessage && <p className="message">{roleMessage}</p>}
        </>
      )}
    </div>
  );
}

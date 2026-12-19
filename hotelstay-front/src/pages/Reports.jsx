import { useEffect, useState } from "react";
import { request } from "../api";

function today() {
  return new Date().toISOString().slice(0, 10);
}

export default function Reports({ role }) {
  const [message, setMessage] = useState("");

  // загрузка отеля (Admin и Manager)
  const [date, setDate] = useState(today());
  const [occupancy, setOccupancy] = useState(null);

  // выручка (только Admin)
  const [from, setFrom] = useState(today());
  const [to, setTo] = useState(today());
  const [revenue, setRevenue] = useState(null);

  // назначение роли (только Admin)
  const [email, setEmail] = useState("");
  const [newRole, setNewRole] = useState("Manager");
  const [roleMessage, setRoleMessage] = useState("");

  async function loadOccupancy() {
    setMessage("");
    const res = await request("GET", "/v1/reservations/occupancy?date=" + date);
    if (res.ok) setOccupancy(res.data);
    else setMessage(res.message);
  }

  useEffect(() => {
    loadOccupancy();
  }, []);

  async function loadRevenue(e) {
    e.preventDefault();
    setMessage("");
    const res = await request("GET", "/v1/reservations/revenue?from=" + from + "&to=" + to);
    if (res.ok) setRevenue(res.data);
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

      <h3>Загрузка отеля</h3>
      <div className="panel row">
        <input type="date" value={date} onChange={(e) => setDate(e.target.value)} />
        <button onClick={loadOccupancy}>Показать</button>
      </div>
      {occupancy && (
        <p>
          Занято номеров: {occupancy.occupiedRooms} из {occupancy.totalRooms} ({occupancy.occupancyPercent}%)
        </p>
      )}

      {role === "Admin" && (
        <>
          <h3>Выручка</h3>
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

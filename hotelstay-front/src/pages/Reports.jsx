import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang, fmtDate, fmtDateTime, isoDate } from "../i18n.jsx";
import LineChart from "../LineChart.jsx";
import Select from "../Select.jsx";

// дата со сдвигом в днях: 0 - сегодня, -1 - вчера
function shiftDate(base, days) {
  const d = new Date(base);
  d.setDate(d.getDate() + days);
  return isoDate(d);
}

function today() {
  return isoDate();
}

// Понятный текст действия из журнала
function auditText(a, tr, st) {
  const id = a.objectId;
  switch (a.action) {
    case "ReservationCreated": return tr("Создана бронь №{id}", { id });
    case "ReservationStatus": return tr("Бронь №{id}: статус «{status}»", { id, status: st(a.details) });
    case "PaymentAdded": return tr("Бронь №{id}: принята оплата {sum}", { id, sum: a.details });
    case "RoomChanged": return tr("Бронь №{id}: переселение в номер {room}", { id, room: a.details });
    case "RoomTypePrice": return tr("Тип номера №{id}: цена {sum}", { id, sum: a.details });
    case "ServicePrice": return tr("Услуга №{id}: цена {sum}", { id, sum: a.details });
    case "RoomBlockCreated": return tr("Заблокирован номер (id {id}): {period}", { id, period: a.details });
    case "RoomBlockDeleted": return tr("Снята блокировка номера (id {id})", { id });
    case "RoomCleaned": return tr("Номер (id {id}) убран", { id });
    case "MaintenanceStatus": return tr("Заявка №{id}: статус «{status}»", { id, status: st(a.details) });
    default: return a.action;
  }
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
  const [periodPopular, setPeriodPopular] = useState([]);
  const [typeRevenue, setTypeRevenue] = useState([]);
  const [current, setCurrent] = useState([]);
  const [reviews, setReviews] = useState(null);
  const [cleanLog, setCleanLog] = useState([]);
  const [audit, setAudit] = useState([]);

  const [phone, setPhone] = useState("");
  const [newRole, setNewRole] = useState("Manager");
  const [roleMessage, setRoleMessage] = useState("");

  // данные для графика: за 7 дней до выбранной даты
  const [series, setSeries] = useState([]);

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

  // Manager: выручка по дням, остальные: загрузка по дням
  async function loadSeries() {
    const days = [-6, -5, -4, -3, -2, -1, 0].map((n) => shiftDate(date, n));
    const results = await Promise.all(
      days.map((d) =>
        role === "Manager"
          ? request("GET", "/v1/reservations/revenue?from=" + d + "&to=" + d)
          : request("GET", "/v1/reservations/occupancy?date=" + d)
      )
    );
    setSeries(
      days.map((d, i) => ({
        date: d,
        value: results[i].ok
          ? Number(role === "Manager" ? results[i].data.totalRevenue : results[i].data.occupancyPercent) || 0
          : 0,
      }))
    );

    if (role === "Manager") {
      const pop = await request("GET", "/v1/services/popular?from=" + days[0] + "&to=" + days[6]);
      if (pop.ok) setPopular(pop.data);
    }
  }

  async function loadOther() {
    const deb = await request("GET", "/v1/reservations/debtors");
    if (deb.ok) setDebtors(deb.data);

    const t = await request("GET", "/v1/rooms/types");
    if (t.ok) setTypes(t.data);

    const cur = await request("GET", "/v1/reservations/current");
    if (cur.ok) setCurrent(cur.data);

    const rev = await request("GET", "/v1/reviews/summary");
    if (rev.ok) setReviews(rev.data);

    const clean = await request("GET", "/v1/housekeeping/cleaning-log");
    if (clean.ok) setCleanLog(clean.data);

    const log = await request("GET", "/v1/audit");
    if (log.ok) setAudit(log.data);
  }

  useEffect(() => {
    loadDay();
    loadSeries();
  }, [date]);

  useEffect(() => {
    loadOther();
    if (role === "Manager") loadRevenue();
  }, []);

  async function loadRevenue(e) {
    if (e) e.preventDefault();
    setMessage("");
    const res = await request("GET", "/v1/reservations/revenue?from=" + from + "&to=" + to);
    if (res.ok) setRevenue(res.data);
    else setMessage(res.message);

    const pop = await request("GET", "/v1/services/popular?from=" + from + "&to=" + to);
    if (pop.ok) setPeriodPopular(pop.data);

    const byType = await request("GET", "/v1/reservations/revenue/room-types?from=" + from + "&to=" + to);
    if (byType.ok) setTypeRevenue(byType.data);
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

  const sumDebt = debtors.reduce((sum, d) => sum + Number(d.debt || 0), 0);
  const weekTotal = series.reduce((sum, p) => sum + p.value, 0);
  const isManager = role === "Manager";
  const maxPopular = Math.max(1, ...popular.map((p) => Number(p.revenue) || 0));

  return (
    <div>
      <div className="dash-head">
        <h2>{tr("Отчёты")}</h2>
        <input type="date" value={date} onChange={(e) => setDate(e.target.value)} />
      </div>
      {message && <p className="message">{message}</p>}

      <div className="dash-stats">
        <div className="dash-card stat">
          <span className="stat-title">{tr("Загрузка отеля")}</span>
          <b className="stat-value">{occupancy ? occupancy.occupancyPercent + "%" : "-"}</b>
          <span className="stat-sub">
            {occupancy ? tr("{busy} из {all} номеров", { busy: occupancy.occupiedRooms, all: occupancy.totalRooms }) : ""}
          </span>
        </div>
        <div className="dash-card stat">
          <span className="stat-title">{tr("Заезды")}</span>
          <b className="stat-value">{arrivals.length}</b>
          <span className="stat-sub">{fmtDate(date)}</span>
        </div>
        <div className="dash-card stat">
          <span className="stat-title">{tr("Выезды")}</span>
          <b className="stat-value">{departures.length}</b>
          <span className="stat-sub">{fmtDate(date)}</span>
        </div>
        <div className="dash-card stat">
          <span className="stat-title">{isManager ? tr("Выручка за 7 дней") : tr("Должники")}</span>
          <b className="stat-value">{isManager ? weekTotal : debtors.length}</b>
          <span className="stat-sub">{isManager ? tr("по выселениям") : tr("Долг: {sum}", { sum: sumDebt })}</span>
        </div>
      </div>

      <div className="dash-main">
        <div className="dash-card">
          <div className="dash-title">
            <b>{isManager ? tr("Выручка по дням") : tr("Загрузка по дням, %")}</b>
            <span>{tr("Последние 7 дней")}</span>
          </div>
          <LineChart points={series} />
        </div>

        <div className="dash-card">
          <div className="dash-title">
            <b>{tr("Заезды и выезды")}</b>
            <span>{fmtDate(date)}</span>
          </div>
          {arrivals.length + departures.length === 0 && <p className="empty">{tr("Нет.")}</p>}
          <div className="live">
            {arrivals.map((r) => (
              <div className="live-row" key={"a" + r.id}>
                <span className="dot in" />
                <div>
                  <b>{tr("Номер {n}", { n: r.roomNumber })}: {r.guestName}</b>
                  <small>{tr("Заезд")} · {st(r.status)}</small>
                </div>
              </div>
            ))}
            {departures.map((r) => (
              <div className="live-row" key={"d" + r.id}>
                <span className="dot out" />
                <div>
                  <b>{tr("Номер {n}", { n: r.roomNumber })}: {r.guestName}</b>
                  <small>{tr("Выезд")}</small>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>

      {isManager && (
        <div className="dash-card">
          <div className="dash-title">
            <b>{tr("Популярные услуги")}</b>
            <span>{tr("Последние 7 дней")}</span>
          </div>
          {popular.length === 0 && <p className="empty">{tr("Нет данных.")}</p>}
          {popular.map((p) => (
            <div className="bar-row" key={p.serviceId}>
              <span className="bar-name">{p.name}</span>
              <div className="bar"><i style={{ width: (Number(p.revenue) / maxPopular) * 100 + "%" }} /></div>
              <span className="bar-num">{tr("заказано {count}, выручка {sum}", { count: p.totalQuantity, sum: p.revenue })}</span>
            </div>
          ))}
        </div>
      )}

      <div className="dash-card">
        <div className="dash-title">
          <b>{tr("Состояние номеров на {date}", { date: fmtDate(date) })}</b>
        </div>
        <div className="table-wrap">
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
                  <td><b>{s.roomNumber}</b></td>
                  <td>{s.floor}</td>
                  <td><span className="pill gray">{st(s.status)}</span></td>
                  <td>{s.guestName}</td>
                  <td>{s.needsCleaning ? <span className="pill warn">{tr("нужна")}</span> : ""}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      <div className="dash-card">
        <div className="dash-title">
          <b>{tr("Должники")}</b>
        </div>
        {debtors.length === 0 && <p className="empty">{tr("Долгов нет.")}</p>}
        {debtors.map((d) => {
          const total = Number(d.totalAmount) || 0;
          const paid = Number(d.paidAmount) || 0;
          const percent = total > 0 ? Math.min(100, (paid / total) * 100) : 0;
          return (
            <div className="debtor" key={d.reservationId}>
              <span className="debtor-avatar">{(d.guestName || "?").charAt(0).toUpperCase()}</span>
              <div className="debtor-info">
                <b>{d.guestName}</b>
                <small>{d.phone} · {tr("Номер {n}", { n: d.roomNumber })} · {tr("Бронь №{id}", { id: d.reservationId })}</small>
                <div className="bar"><i style={{ width: percent + "%" }} /></div>
                <small>{tr("Оплачено {paid} из {total}", { paid: paid, total: total })}</small>
              </div>
              <span className="pill bad">{tr("Долг: {sum}", { sum: d.debt })}</span>
            </div>
          );
        })}
      </div>

      <div className="dash-card">
        <div className="dash-title">
          <b>{tr("Сейчас в отеле")}</b>
          <span>{tr("Гостей: {count}", { count: current.length })}</span>
        </div>
        {current.length === 0 && <p className="empty">{tr("Сейчас никто не проживает.")}</p>}
        <div className="live">
          {current.map((r) => (
            <div className="live-row" key={r.id}>
              <span className="dot in" />
              <div>
                <b>{tr("Номер {n}", { n: r.roomNumber })}: {r.guestName}</b>
                <small>{fmtDate(r.checkInDate)} – {fmtDate(r.checkOutDate)}</small>
              </div>
            </div>
          ))}
        </div>
      </div>

      <div className="dash-card">
        <div className="dash-title">
          <b>{tr("Отзывы гостей")}</b>
          <span>{reviews ? tr("Отзывов: {count}", { count: reviews.reviewsCount }) : ""}</span>
        </div>
        {(!reviews || reviews.reviewsCount === 0) && <p className="empty">{tr("Отзывов пока нет.")}</p>}
        {reviews && reviews.reviewsCount > 0 && (
          <>
            <div className="rating-big">
              <b>{reviews.averageRating}</b>
              <span className="stars-line">{"★".repeat(Math.round(reviews.averageRating))}{"☆".repeat(5 - Math.round(reviews.averageRating))}</span>
              <small>{tr("средняя оценка отеля")}</small>
            </div>
            {reviews.rooms.map((x) => (
              <div className="bar-row" key={x.roomId}>
                <span className="bar-name">{tr("Номер {n}", { n: x.roomNumber })}</span>
                <div className="bar"><i style={{ width: (x.averageRating / 5) * 100 + "%" }} /></div>
                <span className="bar-num">{x.averageRating} ★ ({x.reviewsCount})</span>
              </div>
            ))}
            <h4 className="sub-title">{tr("Последние отзывы")}</h4>
            {reviews.latest.map((x) => (
              <div className="review-row" key={x.id}>
                <b>{"★".repeat(x.rating)} {x.guestName}</b>
                <small>{tr("Номер {n}", { n: x.roomNumber })} · {fmtDateTime(x.createdAt)}</small>
                {x.comment && <span>{x.comment}</span>}
              </div>
            ))}
          </>
        )}
      </div>

      <div className="dash-card">
        <div className="dash-title">
          <b>{tr("Журнал уборки")}</b>
        </div>
        {cleanLog.length === 0 && <p className="empty">{tr("Пока никто не убирал номера.")}</p>}
        <div className="log-list">
          {cleanLog.slice(0, 8).map((l) => (
            <div className="log-row" key={l.id}>
              <b>{tr("Номер {n}", { n: l.roomNumber })}</b>
              <span>{l.cleanedBy}</span>
              <small>{fmtDateTime(l.cleanedAt)}</small>
            </div>
          ))}
        </div>
      </div>

      <div className="dash-card">
        <div className="dash-title">
          <b>{tr("Журнал действий")}</b>
        </div>
        {audit.length === 0 && <p className="empty">{tr("Действий пока нет.")}</p>}
        <div className="log-list">
          {audit.slice(0, 15).map((a) => (
            <div className="log-row" key={a.id}>
              <b>{a.userName}</b>
              <span>{auditText(a, tr, st)}</span>
              <small>{fmtDateTime(a.createdAt)}</small>
            </div>
          ))}
        </div>
      </div>

      {role === "Manager" && (
        <div className="dash-card">
          <div className="dash-title">
            <b>{tr("Выручка и услуги за период")}</b>
          </div>
          <form className="period-form" onSubmit={loadRevenue}>
            <input type="date" value={from} onChange={(e) => setFrom(e.target.value)} required />
            <span className="period-dash">–</span>
            <input type="date" value={to} onChange={(e) => setTo(e.target.value)} required />
            <button type="submit">{tr("Показать")}</button>
          </form>
          {revenue && (
            <div className="period-stats">
              <div className="period-item">
                <small>{tr("Выселений")}</small>
                <b>{revenue.totalReservations}</b>
              </div>
              <div className="period-item">
                <small>{tr("Проживание")}</small>
                <b>{revenue.roomsRevenue}</b>
              </div>
              <div className="period-item">
                <small>{tr("Услуги")}</small>
                <b>{revenue.servicesRevenue}</b>
              </div>
              <div className="period-item total">
                <small>{tr("Всего")}</small>
                <b>{revenue.totalRevenue}</b>
              </div>
            </div>
          )}
          {periodPopular.length === 0 && <p className="empty">{tr("Нет данных.")}</p>}
          {periodPopular.map((p) => (
            <div className="bar-row" key={p.serviceId}>
              <span className="bar-name">{p.name}</span>
              <div className="bar"><i style={{ width: (Number(p.revenue) / Math.max(1, ...periodPopular.map((x) => Number(x.revenue) || 0))) * 100 + "%" }} /></div>
              <span className="bar-num">{tr("заказано {count}, выручка {sum}", { count: p.totalQuantity, sum: p.revenue })}</span>
            </div>
          ))}
          <h4 className="sub-title">{tr("Выручка по типам номеров")}</h4>
          {typeRevenue.length === 0 && <p className="empty">{tr("Нет данных.")}</p>}
          {typeRevenue.map((x) => (
            <div className="bar-row" key={x.roomTypeId}>
              <span className="bar-name">{x.roomTypeName}</span>
              <div className="bar"><i style={{ width: (Number(x.roomsRevenue) / Math.max(1, ...typeRevenue.map((y) => Number(y.roomsRevenue) || 0))) * 100 + "%" }} /></div>
              <span className="bar-num">{tr("броней {count}, ночей {nights}, выручка {sum}", { count: x.reservationsCount, nights: x.nights, sum: x.roomsRevenue })}</span>
            </div>
          ))}
        </div>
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

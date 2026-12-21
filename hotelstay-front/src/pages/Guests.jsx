import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang, fmtDate } from "../i18n.jsx";

export default function Guests({ role }) {
  const { tr } = useLang();
  const [guests, setGuests] = useState([]);
  const [message, setMessage] = useState("");
  const [stats, setStats] = useState({});

  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);

  const [editingId, setEditingId] = useState(null);
  const [fullName, setFullName] = useState("");
  const [phone, setPhone] = useState("");
  const [passportNumber, setPassportNumber] = useState("");

  async function load() {
    const res = await request(
      "GET",
      "/v1/guests/search?pageNumber=" + page + "&pageSize=10&name=" + encodeURIComponent(search)
    );
    if (res.ok) {
      setGuests(res.data.items);
      setTotalPages(Math.max(1, res.data.totalPages));
    } else {
      setMessage(res.message);
    }
  }

  useEffect(() => {
    load();
  }, [page, search]);

  function clearForm() {
    setEditingId(null);
    setFullName("");
    setPhone("");
    setPassportNumber("");
  }

  function startEdit(g) {
    setEditingId(g.id);
    setFullName(g.fullName);
    setPhone(g.phone);
    setPassportNumber(g.passportNumber);
  }

  async function saveGuest(e) {
    e.preventDefault();
    setMessage("");
    const body = { fullName, phone, email: null, passportNumber };
    const res = editingId
      ? await request("PUT", "/v1/guests/" + editingId, body)
      : await request("POST", "/v1/guests", body);
    if (res.ok) {
      clearForm();
      load();
    } else {
      setMessage(res.message);
    }
  }

  // показать или скрыть статистику гостя
  async function toggleStats(id) {
    if (stats[id]) {
      const copy = { ...stats };
      delete copy[id];
      setStats(copy);
      return;
    }
    const res = await request("GET", "/v1/guests/" + id + "/statistics");
    if (res.ok) setStats({ ...stats, [id]: res.data });
    else setMessage(res.message);
  }

  async function remove(id) {
    if (!window.confirm(tr("Удалить гостя?"))) return;
    setMessage("");
    const res = await request("DELETE", "/v1/guests/" + id);
    if (res.ok) load();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>{tr("Гости")}</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={saveGuest}>
        <input placeholder={tr("ФИО")} value={fullName} onChange={(e) => setFullName(e.target.value)} required />
        <input placeholder={tr("Телефон")} value={phone} onChange={(e) => setPhone(e.target.value)} required />
        <input placeholder={tr("Паспорт")} value={passportNumber} onChange={(e) => setPassportNumber(e.target.value)} required />
        <button type="submit">{editingId ? tr("Сохранить") : tr("Добавить")}</button>
        {editingId && <button type="button" onClick={clearForm}>{tr("Отмена")}</button>}
      </form>

      <div className="panel row">
        <input
          placeholder={tr("Поиск по имени")}
          value={search}
          onChange={(e) => {
            setSearch(e.target.value);
            setPage(1);
          }}
        />
        <button disabled={page <= 1} onClick={() => setPage(page - 1)}>{tr("Назад")}</button>
        <span>{tr("Страница {page} из {total}", { page, total: totalPages })}</span>
        <button disabled={page >= totalPages} onClick={() => setPage(page + 1)}>{tr("Вперёд")}</button>
      </div>

      {guests.length === 0 && !message && (
        <p className="empty">{tr("Гостей нет.")}</p>
      )}

      <div className="cards">
        {guests.map((g) => (
          <div className="res-card tone-info" key={g.id}>
            <div className="res-room round">{g.fullName[0]}</div>
            <div className="res-guest">
              <b>{g.fullName}</b>
              <span>{tr("Паспорт: {n}", { n: g.passportNumber })}</span>
            </div>
            <div className="res-dates">{g.phone}</div>
            <div className="res-actions">
              <button onClick={() => toggleStats(g.id)}>{tr("Статистика")}</button>
              <button onClick={() => startEdit(g)}>{tr("Изменить")}</button>
              {role === "Admin" && <button onClick={() => remove(g.id)}>{tr("Удалить")}</button>}
            </div>
            {stats[g.id] && (
              <div className="guest-stats">
                <div><small>{tr("Проживаний")}</small><b>{stats[g.id].staysCount}</b></div>
                <div><small>{tr("Ночей")}</small><b>{stats[g.id].totalNights}</b></div>
                <div><small>{tr("Потрачено")}</small><b>{stats[g.id].totalSpent}</b></div>
                <div><small>{tr("Последний выезд")}</small><b>{stats[g.id].lastCheckOutDate ? fmtDate(stats[g.id].lastCheckOutDate) : "—"}</b></div>
              </div>
            )}
          </div>
        ))}
      </div>
    </div>
  );
}

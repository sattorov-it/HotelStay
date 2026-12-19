import { useEffect, useState } from "react";
import { request } from "../api";

export default function Guests({ role }) {
  const [guests, setGuests] = useState([]);
  const [message, setMessage] = useState("");

  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);

  const [editingId, setEditingId] = useState(null);
  const [fullName, setFullName] = useState("");
  const [phone, setPhone] = useState("");
  const [email, setEmail] = useState("");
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
    setEmail("");
    setPassportNumber("");
  }

  function startEdit(g) {
    setEditingId(g.id);
    setFullName(g.fullName);
    setPhone(g.phone);
    setEmail(g.email || "");
    setPassportNumber(g.passportNumber);
  }

  async function saveGuest(e) {
    e.preventDefault();
    setMessage("");
    const body = { fullName, phone, email: email || null, passportNumber };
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

  async function remove(id) {
    if (!window.confirm("Удалить гостя?")) return;
    setMessage("");
    const res = await request("DELETE", "/v1/guests/" + id);
    if (res.ok) load();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>Гости</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={saveGuest}>
        <input placeholder="ФИО" value={fullName} onChange={(e) => setFullName(e.target.value)} required />
        <input placeholder="Телефон" value={phone} onChange={(e) => setPhone(e.target.value)} required />
        <input placeholder="Email (необязательно)" value={email} onChange={(e) => setEmail(e.target.value)} />
        <input placeholder="Паспорт" value={passportNumber} onChange={(e) => setPassportNumber(e.target.value)} required />
        <button type="submit">{editingId ? "Сохранить" : "Добавить"}</button>
        {editingId && <button type="button" onClick={clearForm}>Отмена</button>}
      </form>

      <div className="panel row">
        <input
          placeholder="Поиск по имени"
          value={search}
          onChange={(e) => {
            setSearch(e.target.value);
            setPage(1);
          }}
        />
        <button disabled={page <= 1} onClick={() => setPage(page - 1)}>Назад</button>
        <span>Страница {page} из {totalPages}</span>
        <button disabled={page >= totalPages} onClick={() => setPage(page + 1)}>Вперёд</button>
      </div>

      {guests.length === 0 && !message && (
        <p className="empty">Гостей нет.</p>
      )}

      <div className="panel table-wrap">
      <table>
        <thead>
          <tr>
            <th>ФИО</th>
            <th>Телефон</th>
            <th>Email</th>
            <th>Паспорт</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          {guests.map((g) => (
            <tr key={g.id}>
              <td><span className="avatar">{g.fullName[0]}</span>{g.fullName}</td>
              <td>{g.phone}</td>
              <td>{g.email}</td>
              <td>{g.passportNumber}</td>
              <td>
                <button onClick={() => startEdit(g)}>Изменить</button>
                {role === "Admin" && (
                  <>{" "}<button onClick={() => remove(g.id)}>Удалить</button></>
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

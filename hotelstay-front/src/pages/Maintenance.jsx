import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang, fmtDateTime } from "../i18n.jsx";
import Select from "../Select.jsx";

const tone = { New: "bad", InProgress: "warn", Done: "ok" };

// Заявки на обслуживание номеров: сломан кран, не работает кондиционер
export default function Maintenance() {
  const { tr, st } = useLang();
  const [items, setItems] = useState([]);
  const [rooms, setRooms] = useState([]);
  const [message, setMessage] = useState("");
  const [roomId, setRoomId] = useState("");
  const [description, setDescription] = useState("");

  async function load() {
    const res = await request("GET", "/v1/housekeeping/maintenance");
    if (res.ok) setItems(res.data);
    else setMessage(res.message);
  }

  useEffect(() => {
    async function loadAll() {
      load();
      const r = await request("GET", "/v1/rooms");
      if (r.ok) {
        setRooms(r.data);
        if (r.data.length > 0) setRoomId(r.data[0].id);
      }
    }
    loadAll();
  }, []);

  async function create(e) {
    e.preventDefault();
    setMessage("");
    const res = await request("POST", "/v1/housekeeping/maintenance", { roomId: Number(roomId), description });
    if (res.ok) {
      setDescription("");
      load();
    } else {
      setMessage(res.message);
    }
  }

  async function setStatus(id, status) {
    setMessage("");
    const res = await request("PUT", "/v1/housekeeping/maintenance/" + id + "/status", { status });
    if (res.ok) load();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>{tr("Заявки на обслуживание")}</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={create}>
        <Select value={roomId} onChange={(e) => setRoomId(e.target.value)}>
          {rooms.map((r) => (
            <option key={r.id} value={r.id}>{tr("Номер {n}", { n: r.roomNumber })}</option>
          ))}
        </Select>
        <input
          className="wide-input"
          placeholder={tr("Что случилось? Например: течёт кран")}
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          required
        />
        <button type="submit">{tr("Создать заявку")}</button>
      </form>

      {items.length === 0 && !message && <p className="empty">{tr("Заявок нет.")}</p>}

      <div className="cards">
        {items.map((m) => (
          <div className={"res-card tone-" + tone[m.status]} key={m.id}>
            <div className="res-room">{m.roomNumber}</div>
            <div className="res-guest">
              <b>{m.description}</b>
              <span>{m.createdBy} · {fmtDateTime(m.createdAt)}</span>
            </div>
            <div className="res-status">
              <span className={"pill " + tone[m.status]}>{st(m.status)}</span>
            </div>
            <div className="res-actions">
              {m.status === "New" && <button onClick={() => setStatus(m.id, "InProgress")}>{tr("Взять в работу")}</button>}
              {m.status !== "Done" && <button className="main" onClick={() => setStatus(m.id, "Done")}>{tr("Решено")}</button>}
              {m.status === "Done" && <button onClick={() => setStatus(m.id, "New")}>{tr("Открыть снова")}</button>}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

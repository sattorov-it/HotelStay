import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang, isoDate } from "../i18n.jsx";
import Select from "../Select.jsx";

export default function Rooms({ role }) {
  const { tr, st } = useLang();
  const [rooms, setRooms] = useState([]);
  const [types, setTypes] = useState([]);
  const [message, setMessage] = useState("");

  const [roomNumber, setRoomNumber] = useState("");
  const [roomTypeId, setRoomTypeId] = useState("");
  const [floor, setFloor] = useState(1);

  // кто живёт или забронировал номер на выбранную дату (roomId -> { status, guestName })
  const [date, setDate] = useState(isoDate());
  const [busy, setBusy] = useState({});

  async function load() {
    const res = await request("GET", "/v1/rooms");
    if (res.ok) setRooms(res.data);
    else setMessage(res.message);

    const statuses = await request("GET", "/v1/rooms/statuses?date=" + date);
    if (statuses.ok) {
      const map = {};
      statuses.data.forEach((s) => (map[s.roomId] = s));
      setBusy(map);
    }

    const typesRes = await request("GET", "/v1/rooms/types");
    if (typesRes.ok) {
      setTypes(typesRes.data);
      if (typesRes.data.length > 0 && roomTypeId === "") setRoomTypeId(typesRes.data[0].id);
    }
  }

  useEffect(() => {
    load();
  }, [date]);

  async function addRoom(e) {
    e.preventDefault();
    setMessage("");
    const res = await request("POST", "/v1/rooms", {
      roomNumber,
      roomTypeId: Number(roomTypeId),
      floor: Number(floor),
    });
    if (res.ok) {
      setRoomNumber("");
      load();
    } else {
      setMessage(res.message);
    }
  }

  // включить или отключить номер
  async function toggleActive(r) {
    setMessage("");
    const res = await request("PUT", "/v1/rooms/" + r.id, {
      roomTypeId: r.roomTypeId,
      floor: r.floor,
      isActive: !r.isActive,
    });
    if (res.ok) load();
    else setMessage(res.message);
  }

  // удаление номера без броней (только Admin)
  async function removeRoom(id) {
    if (!window.confirm(tr("Удалить номер?"))) return;
    setMessage("");
    const res = await request("DELETE", "/v1/rooms/" + id);
    if (res.ok) load();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>{tr("Номера")}</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={addRoom}>
        <input
          placeholder={tr("Номер комнаты")}
          value={roomNumber}
          onChange={(e) => setRoomNumber(e.target.value)}
          required
        />
        <Select value={roomTypeId} onChange={(e) => setRoomTypeId(e.target.value)}>
          {types.map((t) => (
            <option key={t.id} value={t.id}>{t.name}</option>
          ))}
        </Select>
        <input
          type="number"
          placeholder={tr("Этаж")}
          value={floor}
          onChange={(e) => setFloor(e.target.value)}
        />
        <button type="submit">{tr("Добавить")}</button>
      </form>

      <div className="legend">
        <label className="field">
          <span>{tr("Состояние на дату")}</span>
          <input type="date" value={date} onChange={(e) => setDate(e.target.value)} />
        </label>
        <span className="pill bad">{tr("Занят")}</span>
        <span className="pill info">{tr("Забронирован")}</span>
        <span className="pill ok">{tr("Свободен")}</span>
      </div>

      {rooms.length === 0 && !message && (
        <p className="empty">{tr("Номеров пока нет. Добавьте первый в форме выше.")}</p>
      )}

      <div className="rc-grid">
        {rooms.map((r) => {
          const b = busy[r.id];
          let state = "free";
          let label = tr("Свободен");
          if (!r.isActive) { state = "off"; label = tr("Не активен"); }
          else if (b && b.status === "Occupied") { state = "busy"; label = st("Occupied"); }
          else if (b && b.status === "Reserved") { state = "res"; label = st("Reserved"); }
          else if (r.needsCleaning) { state = "clean"; label = tr("Нужна уборка"); }
          const guest = state === "busy" || state === "res" ? b.guestName : "";
          return (
            <div className={"rc " + state} key={r.id}>
              <div className="rc-big">{r.roomNumber}</div>
              <span className="rc-chip"><i />{label}</span>
              <div className="rc-num">{r.roomNumber}</div>
              <div className="rc-type">{r.roomTypeName}</div>
              <div className="rc-meta">{tr("Этаж {floor} · мест: {n}", { floor: r.floor, n: r.capacity })}</div>
              <div className="rc-guest">
                {guest ? (
                  <>
                    <span className="rc-av">{guest.charAt(0).toUpperCase()}</span>
                    <span>{guest}</span>
                  </>
                ) : (
                  <small>{state === "free" ? tr("Можно бронировать") : state === "clean" ? tr("Ждёт горничную") : ""}</small>
                )}
              </div>
              <div className="rc-foot">
                <div className="rc-price">{r.basePrice} <small>{tr("за ночь")}</small></div>
                <div className="rc-btns">
                  <button className="rc-btn" onClick={() => toggleActive(r)}>{r.isActive ? tr("Отключить") : tr("Включить")}</button>
                  {role === "Admin" && <button className="rc-btn light" onClick={() => removeRoom(r.id)}>{tr("Удалить")}</button>}
                </div>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}

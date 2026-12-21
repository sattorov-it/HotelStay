import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang, isoDate, fmtDate } from "../i18n.jsx";
import Select from "../Select.jsx";
import Stepper from "../Stepper.jsx";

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

  // блокировки номеров на даты (ремонт, закрытие)
  const [blocks, setBlocks] = useState([]);
  const [blockRoomId, setBlockRoomId] = useState("");
  const [blockFrom, setBlockFrom] = useState(isoDate());
  const [blockTo, setBlockTo] = useState(isoDate());
  const [blockReason, setBlockReason] = useState("");

  async function loadBlocks() {
    const res = await request("GET", "/v1/room-blocks");
    if (res.ok) setBlocks(res.data);
  }

  async function addBlock(e) {
    e.preventDefault();
    setMessage("");
    const res = await request("POST", "/v1/room-blocks", {
      roomId: Number(blockRoomId),
      startDate: blockFrom,
      endDate: blockTo,
      reason: blockReason,
    });
    if (res.ok) {
      setBlockReason("");
      loadBlocks();
      load();
    } else {
      setMessage(res.message);
    }
  }

  async function removeBlock(id) {
    setMessage("");
    const res = await request("DELETE", "/v1/room-blocks/" + id);
    if (res.ok) {
      loadBlocks();
      load();
    } else {
      setMessage(res.message);
    }
  }

  // поиск свободных номеров на даты
  const [freeFrom, setFreeFrom] = useState(isoDate());
  const [freeTo, setFreeTo] = useState(isoDate(new Date(Date.now() + 86400000)));
  const [freeGuests, setFreeGuests] = useState(1);
  const [freeRooms, setFreeRooms] = useState(null);

  async function findFree(e) {
    e.preventDefault();
    setMessage("");
    const res = await request(
      "GET",
      "/v1/rooms/available?checkIn=" + freeFrom + "&checkOut=" + freeTo + "&guestsCount=" + freeGuests
    );
    if (res.ok) setFreeRooms(res.data);
    else setMessage(res.message);
  }

  async function load() {
    const res = await request("GET", "/v1/rooms");
    if (res.ok) setRooms(res.data);
    else setMessage(res.message);

    loadBlocks();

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

      <h3>{tr("Блокировка номера на даты")}</h3>
      <form className="panel row" onSubmit={addBlock}>
        <Select value={blockRoomId} onChange={(e) => setBlockRoomId(e.target.value)} required>
          <option value="">{tr("Выберите номер")}</option>
          {rooms.map((r) => (
            <option key={r.id} value={r.id}>{tr("Номер {n}", { n: r.roomNumber })}</option>
          ))}
        </Select>
        <input type="date" value={blockFrom} onChange={(e) => setBlockFrom(e.target.value)} required />
        <input type="date" value={blockTo} onChange={(e) => setBlockTo(e.target.value)} required />
        <input placeholder={tr("Причина (ремонт и т.д.)")} value={blockReason} onChange={(e) => setBlockReason(e.target.value)} required />
        <button type="submit">{tr("Заблокировать")}</button>
      </form>
      {blocks.length > 0 && (
        <div className="free-list">
          {blocks.map((b) => (
            <span className="pill gray block-pill" key={b.id}>
              {tr("Номер {n}", { n: b.roomNumber })} · {fmtDate(b.startDate)} – {fmtDate(b.endDate)} · {b.reason}
              <button type="button" className="x" onClick={() => removeBlock(b.id)} title={tr("Снять блокировку")}>×</button>
            </span>
          ))}
        </div>
      )}

      <h3>{tr("Свободные номера на даты")}</h3>
      <form className="panel row" onSubmit={findFree}>
        <input type="date" value={freeFrom} onChange={(e) => setFreeFrom(e.target.value)} required />
        <input type="date" value={freeTo} onChange={(e) => setFreeTo(e.target.value)} required />
        <Stepper value={freeGuests} onChange={(e) => setFreeGuests(e.target.value)} />
        <button type="submit">{tr("Найти")}</button>
      </form>
      {freeRooms && freeRooms.length === 0 && <p className="empty">{tr("Свободных номеров нет.")}</p>}
      {freeRooms && freeRooms.length > 0 && (
        <div className="free-list">
          {freeRooms.map((r) => (
            <span className="pill ok" key={r.id}>
              {tr("Номер {n}", { n: r.roomNumber })} · {r.roomTypeName} · {r.basePrice}
            </span>
          ))}
        </div>
      )}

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
          else if (b && b.status === "Blocked") { state = "off"; label = st("Blocked"); }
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

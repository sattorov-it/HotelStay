import { useEffect, useState } from "react";
import { request } from "../api";

export default function Rooms({ theme, role }) {
  const [rooms, setRooms] = useState([]);
  const [types, setTypes] = useState([]);
  const [message, setMessage] = useState("");
  const [selected, setSelected] = useState(null);

  const [roomNumber, setRoomNumber] = useState("");
  const [roomTypeId, setRoomTypeId] = useState("");
  const [floor, setFloor] = useState(1);

  async function load() {
    const res = await request("GET", "/v1/rooms");
    if (res.ok) setRooms(res.data);
    else setMessage(res.message);

    const typesRes = await request("GET", "/v1/rooms/types");
    if (typesRes.ok) {
      setTypes(typesRes.data);
      if (typesRes.data.length > 0 && roomTypeId === "") setRoomTypeId(typesRes.data[0].id);
    }
  }

  useEffect(() => {
    load();
  }, []);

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
    if (!window.confirm("Удалить номер?")) return;
    setMessage("");
    const res = await request("DELETE", "/v1/rooms/" + id);
    if (res.ok) load();
    else setMessage(res.message);
  }

  // для темы "Башня": этажи сверху вниз
  const floors = [...new Set(rooms.map((r) => r.floor))].sort((a, b) => b - a);

  function windowClass(r) {
    if (!r.isActive) return "off";
    if (r.needsCleaning) return "dirty";
    return "lit";
  }

  return (
    <div>
      <h2>Номера</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={addRoom}>
        <input
          placeholder="Номер комнаты"
          value={roomNumber}
          onChange={(e) => setRoomNumber(e.target.value)}
          required
        />
        <select value={roomTypeId} onChange={(e) => setRoomTypeId(e.target.value)}>
          {types.map((t) => (
            <option key={t.id} value={t.id}>{t.name}</option>
          ))}
        </select>
        <input
          type="number"
          placeholder="Этаж"
          value={floor}
          onChange={(e) => setFloor(e.target.value)}
        />
        <button type="submit">Добавить</button>
      </form>

      {rooms.length === 0 && !message && (
        <p className="empty">Номеров пока нет. Добавьте первый в форме выше.</p>
      )}

      {theme === "tower" && rooms.length > 0 && (
        <div className="tower-wrap">
          <div className="tower">
            <div className="roof">HOTELSTAY</div>
            {floors.map((f) => (
              <div className="floor" key={f}>
                <span className="floor-no">{f}</span>
                <div className="windows">
                  {rooms.filter((r) => r.floor === f).map((r) => (
                    <button
                      key={r.id}
                      className={"window " + windowClass(r) + (selected && selected.id === r.id ? " picked" : "")}
                      onClick={() => setSelected(r)}
                    >
                      {r.roomNumber}
                    </button>
                  ))}
                </div>
              </div>
            ))}
            <div className="entrance">вход</div>
          </div>
          <div className="tower-side">
            <div className="legend">
              <span><i className="dot lit"></i> готов</span>
              <span><i className="dot dirty"></i> нужна уборка</span>
              <span><i className="dot off"></i> не активен</span>
            </div>
            {selected ? (
              <div className="tower-info">
                <div className="big">{selected.roomNumber}</div>
                <div>{selected.roomTypeName}</div>
                <div>Этаж {selected.floor} · мест: {selected.capacity}</div>
                <div className="price">{selected.basePrice} за ночь</div>
              </div>
            ) : (
              <p className="tower-hint">Нажмите на окно, чтобы увидеть номер.</p>
            )}
          </div>
        </div>
      )}

      <div className="rooms">
        {rooms.map((r) => (
          <div className="room" key={r.id}>
            <div className="room-number">{r.roomNumber}</div>
            <div className="room-type">{r.roomTypeName}</div>
            <div className="room-info">
              Этаж {r.floor} · мест: {r.capacity}
            </div>
            <div className="room-price">{r.basePrice} <span>за ночь</span></div>
            <div className="badges">
              {r.needsCleaning && <span className="pill warn">Нужна уборка</span>}
              {!r.isActive && <span className="pill gray">Не активен</span>}
              {r.isActive && !r.needsCleaning && <span className="pill ok">Готов</span>}
            </div>
            <button onClick={() => toggleActive(r)}>{r.isActive ? "Отключить" : "Включить"}</button>
            {role === "Admin" && <button onClick={() => removeRoom(r.id)}>Удалить</button>}
          </div>
        ))}
      </div>
    </div>
  );
}

import { useEffect, useState } from "react";
import { request } from "../api";

export default function Cleaning() {
  const [rooms, setRooms] = useState([]);
  const [message, setMessage] = useState("");

  async function load() {
    const res = await request("GET", "/v1/rooms/cleaning");
    if (res.ok) setRooms(res.data);
    else setMessage(res.message);
  }

  useEffect(() => {
    load();
  }, []);

  async function markClean(id) {
    setMessage("");
    const res = await request("PUT", "/v1/rooms/" + id + "/cleaning", { needsCleaning: false });
    if (res.ok) load();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>Уборка</h2>
      {message && <p className="message">{message}</p>}

      {rooms.length === 0 && !message && (
        <p className="empty">Все номера убраны.</p>
      )}

      <div className="rooms">
        {rooms.map((r) => (
          <div className="room" key={r.id}>
            <div className="room-number">{r.roomNumber}</div>
            <div className="room-type">{r.roomTypeName}</div>
            <div className="room-info">Этаж {r.floor}</div>
            <button onClick={() => markClean(r.id)}>Убрано</button>
          </div>
        ))}
      </div>
    </div>
  );
}

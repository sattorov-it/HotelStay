import { useEffect, useState } from "react";
import { request } from "../api";

export default function Services({ role }) {
  const [services, setServices] = useState([]);
  const [message, setMessage] = useState("");

  const [name, setName] = useState("");
  const [price, setPrice] = useState("");

  async function load() {
    const res = await request("GET", "/v1/services");
    if (res.ok) setServices(res.data);
    else setMessage(res.message);
  }

  useEffect(() => {
    load();
  }, []);

  async function addService(e) {
    e.preventDefault();
    setMessage("");
    const res = await request("POST", "/v1/services", { name, price: Number(price) });
    if (res.ok) {
      setName("");
      setPrice("");
      load();
    } else {
      setMessage(res.message);
    }
  }

  function changePrice(s) {
    const value = window.prompt("Новая цена", s.price);
    if (!value) return;
    update(s, { price: Number(value) });
  }

  async function update(s, changes) {
    setMessage("");
    const res = await request("PUT", "/v1/services/" + s.id, {
      name: s.name,
      price: s.price,
      isActive: s.isActive,
      ...changes,
    });
    if (res.ok) load();
    else setMessage(res.message);
  }

  async function remove(id) {
    if (!window.confirm("Удалить услугу?")) return;
    setMessage("");
    const res = await request("DELETE", "/v1/services/" + id);
    if (res.ok) load();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>Услуги</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={addService}>
        <input placeholder="Название" value={name} onChange={(e) => setName(e.target.value)} required />
        <input
          type="number"
          min="0.01"
          step="0.01"
          placeholder="Цена"
          value={price}
          onChange={(e) => setPrice(e.target.value)}
          required
        />
        <button type="submit">Добавить</button>
      </form>

      {services.length === 0 && !message && (
        <p className="empty">Услуг пока нет. Добавьте первую в форме выше.</p>
      )}

      <div className="panel table-wrap">
        <table>
          <thead>
            <tr>
              <th>Название</th>
              <th>Цена</th>
              <th>Статус</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {services.map((s) => (
              <tr key={s.id}>
                <td>{s.name}</td>
                <td>{s.price}</td>
                <td>
                  <span className={"pill " + (s.isActive ? "ok" : "gray")}>
                    {s.isActive ? "Активна" : "Отключена"}
                  </span>
                </td>
                <td>
                  <button onClick={() => update(s, { isActive: !s.isActive })}>{s.isActive ? "Отключить" : "Включить"}</button>{" "}
                  <button onClick={() => changePrice(s)}>Цена</button>
                  {role === "Admin" && (
                    <>{" "}<button onClick={() => remove(s.id)}>Удалить</button></>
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

import { useEffect, useState } from "react";
import { request } from "../api";
import { useLang } from "../i18n.jsx";

export default function Services({ role }) {
  const { tr } = useLang();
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
    const value = window.prompt(tr("Новая цена"), s.price);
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
    if (!window.confirm(tr("Удалить услугу?"))) return;
    setMessage("");
    const res = await request("DELETE", "/v1/services/" + id);
    if (res.ok) load();
    else setMessage(res.message);
  }

  return (
    <div>
      <h2>{tr("Услуги")}</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={addService}>
        <input placeholder={tr("Название")} value={name} onChange={(e) => setName(e.target.value)} required />
        <input
          type="number"
          min="0.01"
          step="0.01"
          placeholder={tr("Цена")}
          value={price}
          onChange={(e) => setPrice(e.target.value)}
          required
        />
        <button type="submit">{tr("Добавить")}</button>
      </form>

      {services.length === 0 && !message && (
        <p className="empty">{tr("Услуг пока нет. Добавьте первую в форме выше.")}</p>
      )}

      <div className="cards">
        {services.map((s) => (
          <div className={"res-card tone-" + (s.isActive ? "ok" : "gray")} key={s.id}>
            <div className="res-guest">
              <b>{s.name}</b>
            </div>
            <div className="res-status">
              <span className={"pill " + (s.isActive ? "ok" : "gray")}>
                {s.isActive ? tr("Активна") : tr("Отключена")}
              </span>
            </div>
            <div className="res-amount">{s.price}</div>
            <div className="res-actions">
              <button onClick={() => update(s, { isActive: !s.isActive })}>{s.isActive ? tr("Отключить") : tr("Включить")}</button>
              <button onClick={() => changePrice(s)}>{tr("Цена")}</button>
              {role === "Admin" && <button onClick={() => remove(s.id)}>{tr("Удалить")}</button>}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

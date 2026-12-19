import { useEffect, useState } from "react";
import { request } from "../api";

export default function Guests() {
  const [guests, setGuests] = useState([]);
  const [message, setMessage] = useState("");

  const [fullName, setFullName] = useState("");
  const [phone, setPhone] = useState("");
  const [email, setEmail] = useState("");
  const [passportNumber, setPassportNumber] = useState("");

  async function load() {
    const res = await request("GET", "/v1/guests/search?pageNumber=1&pageSize=100");
    if (res.ok) setGuests(res.data.items);
    else setMessage(res.message);
  }

  useEffect(() => {
    load();
  }, []);

  async function addGuest(e) {
    e.preventDefault();
    setMessage("");
    const res = await request("POST", "/v1/guests", {
      fullName,
      phone,
      email: email || null,
      passportNumber,
    });
    if (res.ok) {
      setFullName("");
      setPhone("");
      setEmail("");
      setPassportNumber("");
      load();
    } else {
      setMessage(res.message);
    }
  }

  return (
    <div>
      <h2>Гости</h2>
      {message && <p className="message">{message}</p>}

      <form className="panel row" onSubmit={addGuest}>
        <input placeholder="ФИО" value={fullName} onChange={(e) => setFullName(e.target.value)} required />
        <input placeholder="Телефон" value={phone} onChange={(e) => setPhone(e.target.value)} required />
        <input placeholder="Email (необязательно)" value={email} onChange={(e) => setEmail(e.target.value)} />
        <input placeholder="Паспорт" value={passportNumber} onChange={(e) => setPassportNumber(e.target.value)} required />
        <button type="submit">Добавить</button>
      </form>

      {guests.length === 0 && !message && (
        <p className="empty">Гостей пока нет. Добавьте первого в форме выше.</p>
      )}

      <div className="panel table-wrap">
      <table>
        <thead>
          <tr>
            <th>ФИО</th>
            <th>Телефон</th>
            <th>Email</th>
            <th>Паспорт</th>
          </tr>
        </thead>
        <tbody>
          {guests.map((g) => (
            <tr key={g.id}>
              <td><span className="avatar">{g.fullName[0]}</span>{g.fullName}</td>
              <td>{g.phone}</td>
              <td>{g.email}</td>
              <td>{g.passportNumber}</td>
            </tr>
          ))}
        </tbody>
      </table>
      </div>
    </div>
  );
}

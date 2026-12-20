import { Children, useEffect, useRef, useState } from "react";

// Красивый выпадающий список. Используется так же, как обычный <select>:
// <Select value={x} onChange={(e) => setX(e.target.value)}><option value="1">Один</option></Select>
export default function Select({ value, onChange, children, required, className }) {
  const [open, setOpen] = useState(false);
  const box = useRef(null);

  const options = Children.toArray(children)
    .filter((c) => c && c.props)
    .map((c) => ({
      value: String(c.props.value ?? ""),
      label: Children.toArray(c.props.children).join(""),
    }));

  const current = options.find((o) => o.value === String(value ?? "")) || options[0];

  // закрываем список при клике снаружи
  useEffect(() => {
    function close(e) {
      if (box.current && !box.current.contains(e.target)) setOpen(false);
    }
    document.addEventListener("mousedown", close);
    return () => document.removeEventListener("mousedown", close);
  }, []);

  function choose(v) {
    setOpen(false);
    onChange({ target: { value: v } });
  }

  function onKeyDown(e) {
    if (e.key === "Escape") setOpen(false);
    if (e.key === "ArrowDown" || e.key === "ArrowUp") {
      e.preventDefault();
      const i = options.findIndex((o) => o === current);
      const next = options[Math.min(options.length - 1, Math.max(0, i + (e.key === "ArrowDown" ? 1 : -1)))];
      if (next) choose(next.value);
    }
  }

  return (
    <div className={"select " + (className || "")} ref={box} onKeyDown={onKeyDown}>
      <button type="button" className="select-btn" onClick={() => setOpen(!open)}>
        <span>{current ? current.label : ""}</span>
        <svg width="12" height="8" viewBox="0 0 12 8" className={open ? "up" : ""}>
          <path d="M1 1.5 6 6.5 11 1.5" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" />
        </svg>
      </button>
      {required && <input className="select-required" tabIndex={-1} required value={current ? current.value : ""} onChange={() => {}} />}
      {open && (
        <div className="select-list">
          {options.map((o) => (
            <button
              type="button"
              key={o.value}
              className={"select-item" + (o === current ? " chosen" : "")}
              onClick={() => choose(o.value)}
            >
              {o.label}
            </button>
          ))}
        </div>
      )}
    </div>
  );
}

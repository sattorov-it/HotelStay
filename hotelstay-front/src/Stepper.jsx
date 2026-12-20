// Число с кнопками − и + (вместо стандартных стрелочек)
export default function Stepper({ value, onChange, min = 1 }) {
  function set(n) {
    onChange({ target: { value: String(Math.max(min, n)) } });
  }
  const n = Number(value) || min;
  return (
    <div className="stepper">
      <button type="button" onClick={() => set(n - 1)}>−</button>
      <input type="number" min={min} value={value} onChange={onChange} />
      <button type="button" onClick={() => set(n + 1)}>+</button>
    </div>
  );
}

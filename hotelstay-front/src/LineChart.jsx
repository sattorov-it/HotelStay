// Простой график-линия с заливкой. points: [{ date: "2026-12-20", value: 120 }]
export default function LineChart({ points }) {
  const W = 640;
  const H = 220;
  const padX = 24;
  const padTop = 20;
  const padBottom = 30;

  if (!points || points.length === 0) return <div style={{ height: H }} />;

  const max = Math.max(1, ...points.map((p) => p.value));
  const stepX = (W - padX * 2) / Math.max(1, points.length - 1);
  const xy = points.map((p, i) => [
    padX + i * stepX,
    padTop + (1 - p.value / max) * (H - padTop - padBottom),
  ]);

  // плавная линия через середины отрезков
  let line = "M " + xy[0][0] + " " + xy[0][1];
  for (let i = 1; i < xy.length; i++) {
    const midX = (xy[i - 1][0] + xy[i][0]) / 2;
    line += " C " + midX + " " + xy[i - 1][1] + ", " + midX + " " + xy[i][1] + ", " + xy[i][0] + " " + xy[i][1];
  }
  const last = xy[xy.length - 1];
  const area = line + " L " + last[0] + " " + (H - padBottom) + " L " + xy[0][0] + " " + (H - padBottom) + " Z";

  return (
    <svg viewBox={"0 0 " + W + " " + H} className="chart" role="img">
      <defs>
        <linearGradient id="chartFill" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor="#c2410c" stopOpacity="0.28" />
          <stop offset="100%" stopColor="#c2410c" stopOpacity="0" />
        </linearGradient>
      </defs>
      {[0, 0.5, 1].map((k) => (
        <line key={k} x1={padX} x2={W - padX} y1={padTop + k * (H - padTop - padBottom)} y2={padTop + k * (H - padTop - padBottom)} stroke="#e3e8f0" />
      ))}
      <path d={area} fill="url(#chartFill)" />
      <path d={line} fill="none" stroke="#c2410c" strokeWidth="3" strokeLinecap="round" />
      {xy.map((p, i) => (
        <g key={i}>
          <circle cx={p[0]} cy={p[1]} r="5" fill="#fff" stroke="#c2410c" strokeWidth="3">
            <title>{points[i].date + ": " + points[i].value}</title>
          </circle>
          <text x={p[0]} y={H - 8} textAnchor="middle" fontSize="12" fill="#4b5a75">
            {points[i].date.slice(8, 10) + "." + points[i].date.slice(5, 7)}
          </text>
          <text x={p[0]} y={p[1] - 12} textAnchor="middle" fontSize="12" fontWeight="700" fill="#0b1b3a">
            {points[i].value}
          </text>
        </g>
      ))}
    </svg>
  );
}

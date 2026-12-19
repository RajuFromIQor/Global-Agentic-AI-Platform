export function BrandMark() {
  return <svg viewBox="0 0 40 40" aria-hidden="true" className="brand-mark"><defs><linearGradient id="brand-gradient" x1="0" y1="0" x2="1" y2="1"><stop stopColor="#ad83ff"/><stop offset="1" stopColor="#5577ff"/></linearGradient></defs><path d="M3 7h9l8 17L28 7h9L23 34h-6z" fill="url(#brand-gradient)"/><path d="M15 7h10l-5 10z" fill="#c7b4ff"/></svg>;
}
export function Brand() { return <div className="brand"><BrandMark/><div><strong>vGPT</strong><span>Agentic AI Platform</span></div></div>; }

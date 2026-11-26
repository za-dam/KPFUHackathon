"""Ретро-звуки и музыка для «Зилант и сломанные законы»: синтез кодом (numpy), 22050 Гц, 16 бит, моно."""
import numpy as np, wave, os
SR = 22050
OUT = os.path.dirname(os.path.abspath(__file__))
os.makedirs(OUT, exist_ok=True)
rng = np.random.default_rng(7)

def save(name, x, peak=0.85):
    x = np.asarray(x, dtype=np.float64)
    m = np.max(np.abs(x)) or 1.0
    x = (x / m * peak * 32767).astype(np.int16)
    with wave.open(os.path.join(OUT, name), "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes(x.tobytes())

def t(dur): return np.arange(int(SR * dur)) / SR
def env(n, a=0.005, r=0.08):
    e = np.ones(n); A = int(a*SR); Rr = int(r*SR)
    if A: e[:A] = np.linspace(0, 1, A)
    if Rr: e[-Rr:] *= np.linspace(1, 0, Rr)
    return e
def square(freq, tt, duty=0.5):
    ph = np.cumsum(freq / SR) if np.ndim(freq) else freq * tt
    return np.where((ph % 1.0) < duty, 1.0, -1.0)
def tri(freq, tt):
    ph = np.cumsum(freq / SR) if np.ndim(freq) else freq * tt
    return 2 * np.abs(2 * (ph % 1.0) - 1) - 1

# UI click: short high blip
tt = t(0.06); save("ui_click.wav", square(1400, tt, 0.25) * np.exp(-tt * 70), 0.6)

# Jump: rising chirp
tt = t(0.18); f = np.linspace(260, 720, len(tt))
save("jump.wav", square(f, tt, 0.25) * env(len(tt), 0.002, 0.07), 0.55)

# Pickup: two-note arpeggio (E6, B6)
a = t(0.07); b = t(0.16)
save("pickup.wav", np.concatenate([square(1318.5, a, 0.5) * env(len(a), 0.002, 0.01),
                                    square(1975.5, b, 0.5) * env(len(b), 0.002, 0.12)]), 0.5)

# Resonance: wobbling sine pair with tremolo
tt = t(0.55)
x = np.sin(2*np.pi*440*tt + 3*np.sin(2*np.pi*6*tt)) + 0.6*np.sin(2*np.pi*660*tt)
x *= (0.6 + 0.4*np.sin(2*np.pi*14*tt)) * env(len(tt), 0.02, 0.25)
save("resonance.wav", x, 0.6)

# Dragon wing: two filtered noise whooshes
def whoosh(dur):
    n = rng.standard_normal(int(SR*dur))
    k = np.ones(40) / 40; n = np.convolve(n, k, mode="same")
    e = np.sin(np.linspace(0, np.pi, len(n))) ** 2
    return n * e
gap = np.zeros(int(SR*0.12))
save("dragon_wing.wav", np.concatenate([whoosh(0.32), gap, whoosh(0.32)]), 0.8)

# Death: falling tone + noise burst
tt = t(0.45); f = np.linspace(520, 90, len(tt))
x = square(f, tt, 0.5) * env(len(tt), 0.002, 0.2) + 0.3 * rng.standard_normal(len(tt)) * np.exp(-tt*12)
save("death.wav", x, 0.55)

# Discover: rising major arpeggio C-E-G-C (law restored)
notes = [523.25, 659.25, 783.99, 1046.5]
parts = []
for i, fr in enumerate(notes):
    d = 0.11 if i < 3 else 0.45
    tt = t(d); parts.append((square(fr, tt, 0.5)*0.6 + tri(fr/2, tt)*0.4) * env(len(tt), 0.003, 0.05 if i < 3 else 0.35))
save("discover.wav", np.concatenate(parts), 0.55)




# ======================= Дополнительные звуки действий =======================
# Шаг: короткий мягкий щелчок
tt = t(0.035); save("step.wav", (rng.standard_normal(len(tt)) * 0.5 + square(180, tt, 0.5) * 0.5) * np.exp(-tt * 110), 0.4)
# Приземление: глухой удар
tt = t(0.12); f = np.linspace(160, 60, len(tt))
save("land.wav", (tri(f, tt) + 0.4 * rng.standard_normal(len(tt)) * np.exp(-tt * 60)) * np.exp(-tt * 28), 0.6)
# Чекпоинт: флажок — восходящая пара нот + блеск
a = t(0.08); b = t(0.22)
save("checkpoint.wav", np.concatenate([square(784, a, 0.25) * env(len(a), 0.002, 0.01),
                                        (square(1175, b, 0.25) + 0.5 * np.sin(2*np.pi*2350*b)) * env(len(b), 0.002, 0.18)]), 0.5)
# Отказ: «нельзя» — два низких гудка
a = t(0.11); g = np.zeros(int(SR * 0.04))
save("denied.wav", np.concatenate([square(196, a, 0.5) * env(len(a), 0.002, 0.03), g,
                                    square(147, a, 0.5) * env(len(a), 0.002, 0.05)]), 0.45)
# Переключение гравитации: свип вниз/вверх с «пружиной»
tt = t(0.35); f = 300 + 250 * np.sin(2 * np.pi * 3 * tt) * np.exp(-tt * 4)
save("gravity.wav", (np.sin(2*np.pi*np.cumsum(f)/SR) + 0.3 * square(f / 2, tt, 0.5)) * env(len(tt), 0.01, 0.15), 0.55)
# Портал: мерцающий восходящий свип
tt = t(0.4); f = np.linspace(200, 1200, len(tt))
save("portal.wav", np.sin(2*np.pi*np.cumsum(f)/SR) * (0.6 + 0.4*np.sin(2*np.pi*30*tt)) * env(len(tt), 0.01, 0.2), 0.5)
# Реплика Зиланта: короткое «урчание»-трель
tt = t(0.16); f = 330 + 60 * np.sin(2 * np.pi * 18 * tt)
save("zilant.wav", (tri(f, tt) * 0.7 + square(f * 2, tt, 0.25) * 0.3) * env(len(tt), 0.01, 0.08), 0.4)
# Пауза: мягкий двойной щелчок
tt = t(0.05); c = square(900, tt, 0.3) * np.exp(-tt * 80)
save("pause.wav", np.concatenate([c, np.zeros(int(SR*0.03)), square(1200, tt, 0.3) * np.exp(-tt * 80)]), 0.45)
# Уровень пройден: короткая фанфара
seq = [(523.25, 0.1), (659.25, 0.1), (783.99, 0.1), (1046.5, 0.18), (783.99, 0.1), (1046.5, 0.45)]
parts = []
for fr, d in seq:
    tt = t(d); parts.append((square(fr, tt, 0.5) * 0.5 + square(fr * 1.5, tt, 0.25) * 0.2 + tri(fr / 2, tt) * 0.4) * env(len(tt), 0.003, min(0.3, d * 0.6)))
save("finish.wav", np.concatenate(parts), 0.6)
# Штамп «Зачтено»: удар + бумажный шорох
tt = t(0.3)
save("stamp.wav", tri(np.linspace(110, 50, len(tt)), tt) * np.exp(-tt * 18) + 0.5 * rng.standard_normal(len(tt)) * np.exp(-tt * 40), 0.8)


# ======================= Фоновая музыка для каждой сцены =======================
def kick(dur=0.15):
    tt = t(dur); return np.sin(2*np.pi*np.cumsum(np.linspace(120, 40, len(tt)))/SR) * np.exp(-tt * 22)
def snare(dur=0.12):
    tt = t(dur); return rng.standard_normal(len(tt)) * np.exp(-tt * 30) * 0.6 + tri(190, tt) * np.exp(-tt * 40) * 0.3
def hihat(dur=0.03):
    tt = t(dur); return rng.standard_normal(len(tt)) * np.exp(-tt * 120) * 0.25

def track(bpm, bars, scale, melody, bass, lead_duty, lead_vol, drums, pad=False, extra=None):
    step = 60 / bpm / 2               # восьмые
    n_steps = bars * 8
    out = np.zeros(int(SR * step * n_steps) + SR)
    def put(sig, s, vol=1.0):
        st = int(SR * step * s); out[st:st + len(sig)] += sig[: max(0, len(out) - st)] * vol
    for s in range(n_steps):
        m = melody[s % len(melody)]
        if m is not None:
            fr = 440 * 2 ** (scale[m % len(scale)] / 12 + (m // len(scale)))
            tt = t(step * 0.92)
            put(square(fr, tt, lead_duty) * env(len(tt), 0.004, step * 0.5), s, lead_vol)
        if s % 2 == 0:
            root = bass[(s // 8) % len(bass)]
            tt = t(step * 1.9)
            put(tri(440 * 2 ** (root / 12), tt) * env(len(tt), 0.004, 0.1), s, 0.55)
            if pad:
                for k in (0, 7, 12):
                    put(np.sin(2*np.pi*440*2**((root + 24 + k)/12)*tt) * env(len(tt), 0.08, 0.15), s, 0.06)
        if drums:
            if s % 8 == 0 or (drums == 2 and s % 8 == 4): put(kick(), s, 0.8)
            if s % 8 == 4 and drums == 2: put(snare(), s, 0.5)
            if s % 8 == 4 and drums == 1: put(snare(), s, 0.3)
            if s % 2 == 1: put(hihat(), s, 0.8 if drums == 2 else 0.5)
    out = out[: int(SR * step * n_steps)]
    if extra is not None:
        out += extra(len(out))
    return out

PENTA_MINOR = [0, 3, 5, 7, 10]          # ля-минорная пентатоника
PENTA_MAJOR = [0, 2, 4, 7, 9]           # мажорная пентатоника (близка татарскому ладу)
N = None

# Меню: спокойно, загадочно
menu_mel = [0, N, 2, N, 3, N, 2, 1,  0, N, N, N, 4, N, 3, N,  2, N, 3, N, 4, N, 6, 5,  4, N, N, N, 2, N, N, N]
save("music_menu.wav", track(80, 16, PENTA_MINOR, [m - 5 if m is not None else None for m in menu_mel],
                             [-24, -24, -21, -19, -24, -24, -17, -19], 0.5, 0.28, 0, pad=True), 0.7)

# Уровень 1, обсерватория ночью: «звёздные» арпеджио
l1_mel = [0, 2, 4, 7, 4, 2, 0, N,  1, 3, 5, 8, 5, 3, 1, N,  2, 4, 6, 9, 6, 4, 2, N,  1, 3, 4, 6, 4, 3, 1, N]
def twinkle(n):
    sig = np.zeros(n)
    for _ in range(40):
        st = rng.integers(0, n - SR // 4); tt = t(0.2)
        fr = 440 * 2 ** (rng.choice([24, 27, 29, 31, 34]) / 12)
        sig[st:st + len(tt)] += np.sin(2*np.pi*fr*tt) * np.exp(-tt * 18) * 0.08
    return sig
save("music_level1.wav", track(84, 16, PENTA_MINOR, [m - 5 if m is not None else None for m in l1_mel],
                               [-24, -24, -19, -21], 0.25, 0.22, 1, pad=True, extra=twinkle), 0.7)

# Уровень 2, автобег: бодро и быстро
l2_mel = [5, N, 5, 6, 7, N, 6, 5,  4, N, 4, 5, 6, N, 5, 4,  3, N, 3, 4, 5, N, 7, 6,  5, 4, 3, 4, 5, N, N, N]
save("music_level2.wav", track(140, 24, PENTA_MINOR, [m - 5 if m is not None else None for m in l2_mel],
                               [-24, -21, -19, -17], 0.25, 0.3, 2), 0.75)

# Уровень 3, Казанка: мажорная пентатоника + шум реки
l3_mel = [0, N, 2, 3, 4, N, 3, 2,  1, N, 2, N, 0, N, N, N,  4, N, 5, 6, 7, N, 6, 5,  4, 3, 2, 3, 4, N, N, N]
def river(n):
    noise = rng.standard_normal(n)
    k = np.ones(200) / 200
    smooth = np.convolve(noise, k, mode="same")
    swell = 0.6 + 0.4 * np.sin(2 * np.pi * 0.12 * np.arange(n) / SR)
    return smooth * swell * 1.2
save("music_level3.wav", track(104, 16, PENTA_MAJOR, [m - 5 if m is not None else None for m in l3_mel],
                               [-24, -19, -22, -17], 0.5, 0.26, 1, extra=river), 0.7)
print("extra ok")
